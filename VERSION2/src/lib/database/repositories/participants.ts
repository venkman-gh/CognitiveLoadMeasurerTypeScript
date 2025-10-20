import { db } from '@/db';
import { participants, participantExperiments, experiments, participantTasks } from '@/db/schema';
import { eq, count, and } from 'drizzle-orm';
import { Participant, ParticipantWithCounts, ParticipantWithExperiments, ParticipantExperiment } from '../models/participant';
import { randomUUID } from 'crypto';

class ParticipantRepository {
    async getAll(): Promise<Participant[]> {
        try {
            const data = await db.select().from(participants).orderBy(participants.createdAt);
            return data;
        } catch (error) {
            console.error('Error fetching participants:', error);
            throw error;
        }
    }

    async getAllWithCounts(): Promise<ParticipantWithCounts[]> {
        try {
            const data = await db.select({
                id: participants.id,
                name: participants.name,
                createdAt: participants.createdAt,
                updateAt: participants.updateAt,
                experimentCount: count(participantExperiments.experimentId),
                taskCount: count(participantTasks.id)
            })
                .from(participants)
                .leftJoin(participantExperiments, eq(participants.id, participantExperiments.participantId))
                .leftJoin(participantTasks, eq(participantExperiments.id, participantTasks.participantExperimentId))
                .groupBy(participants.id)
                .orderBy(participants.createdAt);

            return data;
        } catch (error) {
            console.error('Error fetching participants with counts:', error);
            throw error;
        }
    }

    async getById(id: string): Promise<Participant | null> {
        try {
            const data = await db.select().from(participants).where(eq(participants.id, id)).limit(1);
            return data[0] || null;
        } catch (error) {
            console.error('Error fetching participant by ID:', error);
            throw error;
        }
    }

    async getByIdWithExperiments(id: string): Promise<ParticipantWithExperiments | null> {
        try {
            // First get the participant with counts
            const participantData = await db.select({
                id: participants.id,
                name: participants.name,
                createdAt: participants.createdAt,
                updateAt: participants.updateAt,
                experimentCount: count(participantExperiments.experimentId),
                taskCount: count(participantTasks.id)
            })
                .from(participants)
                .leftJoin(participantExperiments, eq(participants.id, participantExperiments.participantId))
                .leftJoin(participantTasks, eq(participantExperiments.id, participantTasks.participantExperimentId))
                .where(eq(participants.id, id))
                .groupBy(participants.id)
                .limit(1);

            if (!participantData[0]) return null;

            // Then get the experiments
            const experimentsData = await db.select({
                id: experiments.id,
                title: experiments.title,
                isCompleted: experiments.isCompleted,
                participatedAt: participantExperiments.createdAt
            })
                .from(participantExperiments)
                .innerJoin(experiments, eq(participantExperiments.experimentId, experiments.id))
                .where(eq(participantExperiments.participantId, id))
                .orderBy(participantExperiments.createdAt);

            return {
                ...participantData[0],
                experiments: experimentsData
            };
        } catch (error) {
            console.error('Error fetching participant with experiments by ID:', error);
            throw error;
        }
    }

    async create(participant: Omit<Participant, 'id' | 'createdAt' | 'updateAt'>): Promise<string> {
        try {
            const newId = randomUUID();
            const now = new Date().toISOString();

            await db.insert(participants).values({
                id: newId,
                ...participant,
                createdAt: now,
                updateAt: now
            });

            return newId;
        } catch (error) {
            console.error('Error creating participant:', error);
            throw error;
        }
    }

    async update(id: string, participant: Partial<Participant>): Promise<boolean> {
        try {
            const updates = {
                ...participant,
                updateAt: new Date().toISOString()
            };
            delete updates.id;
            delete updates.createdAt;

            const result = await db.update(participants)
                .set(updates)
                .where(eq(participants.id, id));

            return result.changes > 0;
        } catch (error) {
            console.error('Error updating participant:', error);
            throw error;
        }
    }

    async delete(id: string): Promise<boolean> {
        try {
            const result = await db.delete(participants).where(eq(participants.id, id));
            return result.changes > 0;
        } catch (error) {
            console.error('Error deleting participant:', error);
            throw error;
        }
    }

    // Junction table methods
    async addToExperiment(participantId: string, experimentId: string): Promise<string> {
        try {
            const newId = randomUUID();
            const now = new Date().toISOString();

            await db.insert(participantExperiments).values({
                id: newId,
                participantId,
                experimentId,
                createdAt: now,
                updateAt: now
            });

            return newId;
        } catch (error) {
            console.error('Error adding participant to experiment:', error);
            throw error;
        }
    }

    async removeFromExperiment(participantId: string, experimentId: string): Promise<boolean> {
        try {
            const result = await db.delete(participantExperiments)
                .where(and(
                    eq(participantExperiments.participantId, participantId),
                    eq(participantExperiments.experimentId, experimentId)
                ));

            return result.changes > 0;
        } catch (error) {
            console.error('Error removing participant from experiment:', error);
            throw error;
        }
    }

    async getParticipantExperiments(participantId: string): Promise<ParticipantExperiment[]> {
        try {
            const data = await db.select()
                .from(participantExperiments)
                .where(eq(participantExperiments.participantId, participantId))
                .orderBy(participantExperiments.createdAt);

            return data;
        } catch (error) {
            console.error('Error fetching participant experiments:', error);
            throw error;
        }
    }

    async getExperimentParticipants(experimentId: string): Promise<Participant[]> {
        try {
            const data = await db.select({
                id: participants.id,
                name: participants.name,
                createdAt: participants.createdAt,
                updateAt: participants.updateAt
            })
                .from(participantExperiments)
                .innerJoin(participants, eq(participantExperiments.participantId, participants.id))
                .where(eq(participantExperiments.experimentId, experimentId))
                .orderBy(participants.name);

            return data;
        } catch (error) {
            console.error('Error fetching experiment participants:', error);
            throw error;
        }
    }
}

export const participantRepository = new ParticipantRepository();
export default ParticipantRepository;
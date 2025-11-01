import { db } from '@/db';
import { participants, participantExperiments, experiments, participantTasks } from '@/db/schema';
import { eq, count, and } from 'drizzle-orm';
import { Participant } from '../models/participant';
import { randomUUID } from 'crypto';

class ParticipantRepository {
    async getAll(): Promise<Participant[]> {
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
                description: experiments.description,
                debriefingDescription: experiments.debriefingDescription,
                createdBy: experiments.createdBy,
                isCompleted: experiments.isCompleted,
                randomizeTasks: experiments.randomizeTasks,
                gridComplexityBaselineSize: experiments.gridComplexityBaselineSize,
                createdAt: experiments.createdAt,
                updatedAt: experiments.updateAt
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

    async getParticipantExperiments(participantId: string) {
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

    /**
     * Check if participant name exists for a specific experiment
     */
    async isNameUniqueInExperiment(name: string, experimentId: string): Promise<boolean> {
        try {
            const result = await db
                .select({ id: participants.id })
                .from(participants)
                .innerJoin(
                    participantExperiments,
                    eq(participants.id, participantExperiments.participantId)
                )
                .where(
                    and(
                        eq(participants.name, name),
                        eq(participantExperiments.experimentId, experimentId)
                    )
                )
                .limit(1);

            return result.length === 0;
        } catch (error) {
            console.error('Error checking participant name uniqueness:', error);
            throw error;
        }
    }

    /**
     * Create participant and link to experiment in one transaction
     */
    async createWithExperiment(name: string, experimentId: string): Promise<{ participantId: string; participantExperimentId: string }> {
        try {
            const participantId = randomUUID();
            const participantExperimentId = randomUUID();
            const now = new Date().toISOString();

            // Insert participant
            await db.insert(participants).values({
                id: participantId,
                name,
                createdAt: now,
                updateAt: now,
            });

            // Link to experiment
            await db.insert(participantExperiments).values({
                id: participantExperimentId,
                participantId,
                experimentId,
                createdAt: now,
                updateAt: now,
            });

            return { participantId, participantExperimentId };
        } catch (error) {
            console.error('Error creating participant with experiment:', error);
            throw error;
        }
    }

    /**
     * Record a completed task
     */
    async recordTaskCompletion(data: {
        participantExperimentId: string;
        taskConfigurationId: string;
        windowWidth: number;
        windowHeight: number;
        duration: string;
        dateTime: string;
        nrOfClicks: number;
    }): Promise<string> {
        try {
            const taskId = randomUUID();
            const now = new Date().toISOString();

            // Get participantId from participantExperimentId
            const participantExperiment = await db
                .select({ participantId: participantExperiments.participantId })
                .from(participantExperiments)
                .where(eq(participantExperiments.id, data.participantExperimentId))
                .limit(1);

            const participantId = participantExperiment[0]?.participantId || '';

            await db.insert(participantTasks).values({
                id: taskId,
                participantExperimentId: data.participantExperimentId,
                taskConfigurationId: data.taskConfigurationId,
                windowWidth: data.windowWidth,
                windowHeight: data.windowHeight,
                dateTime: data.dateTime,
                duration: data.duration,
                nrOfClicks: data.nrOfClicks,
                participantId: participantId,
                participantTaskRecordedDataId: '', // Optional
                createdAt: now,
                updateAt: now,
            });

            return taskId;
        } catch (error) {
            console.error('Error recording task completion:', error);
            throw error;
        }
    }

    /**
     * Get completed tasks for a participant experiment
     */
    async getCompletedTaskIds(participantExperimentId: string): Promise<string[]> {
        try {
            const result = await db
                .select({ taskId: participantTasks.taskConfigurationId })
                .from(participantTasks)
                .where(eq(participantTasks.participantExperimentId, participantExperimentId));

            return result.map(r => r.taskId);
        } catch (error) {
            console.error('Error fetching completed tasks:', error);
            throw error;
        }
    }
}

export const participantRepository = new ParticipantRepository();
export default ParticipantRepository;
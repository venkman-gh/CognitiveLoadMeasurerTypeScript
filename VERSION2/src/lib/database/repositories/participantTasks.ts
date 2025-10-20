import { db } from '@/db';
import { participantTasks, participants, tasks, experiments, participantExperiments } from '@/db/schema';
import { eq } from 'drizzle-orm';
import { ParticipantTask, ParticipantTaskWithDetails, ParticipantTaskSummary } from '../models/participantTask';
import { randomUUID } from 'crypto';

class ParticipantTaskRepository {
    async getAll(): Promise<ParticipantTask[]> {
        try {
            const data = await db.select().from(participantTasks).orderBy(participantTasks.dateTime);
            return data;
        } catch (error) {
            console.error('Error fetching participant tasks:', error);
            throw error;
        }
    }

    async getAllWithDetails(): Promise<ParticipantTaskWithDetails[]> {
        try {
            const data = await db.select({
                id: participantTasks.id,
                windowWidth: participantTasks.windowWidth,
                windowHeight: participantTasks.windowHeight,
                dateTime: participantTasks.dateTime,
                duration: participantTasks.duration,
                nrOfClicks: participantTasks.nrOfClicks,
                participantId: participantTasks.participantId,
                participantExperimentId: participantTasks.participantExperimentId,
                taskConfigurationId: participantTasks.taskConfigurationId,
                participantTaskRecordedDataId: participantTasks.participantTaskRecordedDataId,
                createdAt: participantTasks.createdAt,
                updateAt: participantTasks.updateAt,
                participantName: participants.name,
                taskId: tasks.id,
                taskNr: tasks.nr,
                taskDescription: tasks.description,
                taskComplexityScore: tasks.complexityScore,
                experimentId: experiments.id,
                experimentTitle: experiments.title
            })
                .from(participantTasks)
                .innerJoin(participants, eq(participantTasks.participantId, participants.id))
                .innerJoin(tasks, eq(participantTasks.taskConfigurationId, tasks.id))
                .innerJoin(participantExperiments, eq(participantTasks.participantExperimentId, participantExperiments.id))
                .innerJoin(experiments, eq(participantExperiments.experimentId, experiments.id))
                .orderBy(participantTasks.dateTime);

            return data.map(row => ({
                id: row.id,
                windowWidth: row.windowWidth,
                windowHeight: row.windowHeight,
                dateTime: row.dateTime,
                duration: row.duration,
                nrOfClicks: row.nrOfClicks,
                participantId: row.participantId,
                participantExperimentId: row.participantExperimentId,
                taskConfigurationId: row.taskConfigurationId,
                participantTaskRecordedDataId: row.participantTaskRecordedDataId,
                createdAt: row.createdAt,
                updateAt: row.updateAt,
                participant: {
                    id: row.participantId,
                    name: row.participantName
                },
                task: {
                    id: row.taskId,
                    nr: row.taskNr,
                    description: row.taskDescription,
                    complexityScore: row.taskComplexityScore
                },
                experiment: {
                    id: row.experimentId,
                    title: row.experimentTitle
                }
            }));
        } catch (error) {
            console.error('Error fetching participant tasks with details:', error);
            throw error;
        }
    }

    async getSummaries(): Promise<ParticipantTaskSummary[]> {
        try {
            const data = await db.select({
                id: participantTasks.id,
                participantName: participants.name,
                taskNr: tasks.nr,
                experimentTitle: experiments.title,
                duration: participantTasks.duration,
                nrOfClicks: participantTasks.nrOfClicks,
                dateTime: participantTasks.dateTime
            })
                .from(participantTasks)
                .innerJoin(participants, eq(participantTasks.participantId, participants.id))
                .innerJoin(tasks, eq(participantTasks.taskConfigurationId, tasks.id))
                .innerJoin(participantExperiments, eq(participantTasks.participantExperimentId, participantExperiments.id))
                .innerJoin(experiments, eq(participantExperiments.experimentId, experiments.id))
                .orderBy(participantTasks.dateTime);

            return data.map(row => ({
                id: row.id,
                participantName: row.participantName,
                taskNumber: row.taskNr,
                experimentTitle: row.experimentTitle,
                duration: row.duration,
                nrOfClicks: row.nrOfClicks,
                completedAt: row.dateTime,
                performance: 100 // Would need to calculate based on business logic
            }));
        } catch (error) {
            console.error('Error fetching participant task summaries:', error);
            throw error;
        }
    }

    async getById(id: string): Promise<ParticipantTask | null> {
        try {
            const data = await db.select().from(participantTasks).where(eq(participantTasks.id, id)).limit(1);
            return data[0] || null;
        } catch (error) {
            console.error('Error fetching participant task by ID:', error);
            throw error;
        }
    }

    async getByIdWithDetails(id: string): Promise<ParticipantTaskWithDetails | null> {
        try {
            const data = await db.select({
                id: participantTasks.id,
                windowWidth: participantTasks.windowWidth,
                windowHeight: participantTasks.windowHeight,
                dateTime: participantTasks.dateTime,
                duration: participantTasks.duration,
                nrOfClicks: participantTasks.nrOfClicks,
                participantId: participantTasks.participantId,
                participantExperimentId: participantTasks.participantExperimentId,
                taskConfigurationId: participantTasks.taskConfigurationId,
                participantTaskRecordedDataId: participantTasks.participantTaskRecordedDataId,
                createdAt: participantTasks.createdAt,
                updateAt: participantTasks.updateAt,
                participantName: participants.name,
                taskId: tasks.id,
                taskNr: tasks.nr,
                taskDescription: tasks.description,
                taskComplexityScore: tasks.complexityScore,
                experimentId: experiments.id,
                experimentTitle: experiments.title
            })
                .from(participantTasks)
                .innerJoin(participants, eq(participantTasks.participantId, participants.id))
                .innerJoin(tasks, eq(participantTasks.taskConfigurationId, tasks.id))
                .innerJoin(participantExperiments, eq(participantTasks.participantExperimentId, participantExperiments.id))
                .innerJoin(experiments, eq(participantExperiments.experimentId, experiments.id))
                .where(eq(participantTasks.id, id))
                .limit(1);

            if (!data[0]) return null;

            const row = data[0];
            return {
                id: row.id,
                windowWidth: row.windowWidth,
                windowHeight: row.windowHeight,
                dateTime: row.dateTime,
                duration: row.duration,
                nrOfClicks: row.nrOfClicks,
                participantId: row.participantId,
                participantExperimentId: row.participantExperimentId,
                taskConfigurationId: row.taskConfigurationId,
                participantTaskRecordedDataId: row.participantTaskRecordedDataId,
                createdAt: row.createdAt,
                updateAt: row.updateAt,
                participant: {
                    id: row.participantId,
                    name: row.participantName
                },
                task: {
                    id: row.taskId,
                    nr: row.taskNr,
                    description: row.taskDescription,
                    complexityScore: row.taskComplexityScore
                },
                experiment: {
                    id: row.experimentId,
                    title: row.experimentTitle
                }
            };
        } catch (error) {
            console.error('Error fetching participant task with details by ID:', error);
            throw error;
        }
    }

    async create(participantTask: Omit<ParticipantTask, 'id' | 'createdAt' | 'updateAt'>): Promise<string> {
        try {
            const newId = randomUUID();
            const now = new Date().toISOString();

            await db.insert(participantTasks).values({
                id: newId,
                ...participantTask,
                createdAt: now,
                updateAt: now
            });

            return newId;
        } catch (error) {
            console.error('Error creating participant task:', error);
            throw error;
        }
    }

    async update(id: string, participantTask: Partial<ParticipantTask>): Promise<boolean> {
        try {
            const updates = {
                ...participantTask,
                updateAt: new Date().toISOString()
            };
            delete updates.id;
            delete updates.createdAt;

            const result = await db.update(participantTasks)
                .set(updates)
                .where(eq(participantTasks.id, id));

            return result.changes > 0;
        } catch (error) {
            console.error('Error updating participant task:', error);
            throw error;
        }
    }

    async delete(id: string): Promise<boolean> {
        try {
            const result = await db.delete(participantTasks).where(eq(participantTasks.id, id));
            return result.changes > 0;
        } catch (error) {
            console.error('Error deleting participant task:', error);
            throw error;
        }
    }

    async getByParticipant(participantId: string): Promise<ParticipantTask[]> {
        try {
            const data = await db.select()
                .from(participantTasks)
                .where(eq(participantTasks.participantId, participantId))
                .orderBy(participantTasks.dateTime);

            return data;
        } catch (error) {
            console.error('Error fetching tasks by participant:', error);
            throw error;
        }
    }

    async getByExperiment(experimentId: string): Promise<ParticipantTaskWithDetails[]> {
        try {
            const data = await db.select({
                id: participantTasks.id,
                windowWidth: participantTasks.windowWidth,
                windowHeight: participantTasks.windowHeight,
                dateTime: participantTasks.dateTime,
                duration: participantTasks.duration,
                nrOfClicks: participantTasks.nrOfClicks,
                participantId: participantTasks.participantId,
                participantExperimentId: participantTasks.participantExperimentId,
                taskConfigurationId: participantTasks.taskConfigurationId,
                participantTaskRecordedDataId: participantTasks.participantTaskRecordedDataId,
                createdAt: participantTasks.createdAt,
                updateAt: participantTasks.updateAt,
                participantName: participants.name,
                taskId: tasks.id,
                taskNr: tasks.nr,
                taskDescription: tasks.description,
                taskComplexityScore: tasks.complexityScore,
                experimentTitle: experiments.title
            })
                .from(participantTasks)
                .innerJoin(participants, eq(participantTasks.participantId, participants.id))
                .innerJoin(tasks, eq(participantTasks.taskConfigurationId, tasks.id))
                .innerJoin(participantExperiments, eq(participantTasks.participantExperimentId, participantExperiments.id))
                .innerJoin(experiments, eq(participantExperiments.experimentId, experiments.id))
                .where(eq(experiments.id, experimentId))
                .orderBy(participantTasks.dateTime);

            return data.map(row => ({
                id: row.id,
                windowWidth: row.windowWidth,
                windowHeight: row.windowHeight,
                dateTime: row.dateTime,
                duration: row.duration,
                nrOfClicks: row.nrOfClicks,
                participantId: row.participantId,
                participantExperimentId: row.participantExperimentId,
                taskConfigurationId: row.taskConfigurationId,
                participantTaskRecordedDataId: row.participantTaskRecordedDataId,
                createdAt: row.createdAt,
                updateAt: row.updateAt,
                participant: {
                    id: row.participantId,
                    name: row.participantName
                },
                task: {
                    id: row.taskId,
                    nr: row.taskNr,
                    description: row.taskDescription,
                    complexityScore: row.taskComplexityScore
                },
                experiment: {
                    id: experimentId,
                    title: row.experimentTitle
                }
            }));
        } catch (error) {
            console.error('Error fetching tasks by experiment:', error);
            throw error;
        }
    }

    async getByTask(taskId: string): Promise<ParticipantTaskWithDetails[]> {
        try {
            const data = await db.select({
                id: participantTasks.id,
                windowWidth: participantTasks.windowWidth,
                windowHeight: participantTasks.windowHeight,
                dateTime: participantTasks.dateTime,
                duration: participantTasks.duration,
                nrOfClicks: participantTasks.nrOfClicks,
                participantId: participantTasks.participantId,
                participantExperimentId: participantTasks.participantExperimentId,
                taskConfigurationId: participantTasks.taskConfigurationId,
                participantTaskRecordedDataId: participantTasks.participantTaskRecordedDataId,
                createdAt: participantTasks.createdAt,
                updateAt: participantTasks.updateAt,
                participantName: participants.name,
                taskNr: tasks.nr,
                taskDescription: tasks.description,
                taskComplexityScore: tasks.complexityScore,
                experimentId: experiments.id,
                experimentTitle: experiments.title
            })
                .from(participantTasks)
                .innerJoin(participants, eq(participantTasks.participantId, participants.id))
                .innerJoin(tasks, eq(participantTasks.taskConfigurationId, tasks.id))
                .innerJoin(participantExperiments, eq(participantTasks.participantExperimentId, participantExperiments.id))
                .innerJoin(experiments, eq(participantExperiments.experimentId, experiments.id))
                .where(eq(tasks.id, taskId))
                .orderBy(participantTasks.dateTime);

            return data.map(row => ({
                id: row.id,
                windowWidth: row.windowWidth,
                windowHeight: row.windowHeight,
                dateTime: row.dateTime,
                duration: row.duration,
                nrOfClicks: row.nrOfClicks,
                participantId: row.participantId,
                participantExperimentId: row.participantExperimentId,
                taskConfigurationId: row.taskConfigurationId,
                participantTaskRecordedDataId: row.participantTaskRecordedDataId,
                createdAt: row.createdAt,
                updateAt: row.updateAt,
                participant: {
                    id: row.participantId,
                    name: row.participantName
                },
                task: {
                    id: taskId,
                    nr: row.taskNr,
                    description: row.taskDescription,
                    complexityScore: row.taskComplexityScore
                },
                experiment: {
                    id: row.experimentId,
                    title: row.experimentTitle
                }
            }));
        } catch (error) {
            console.error('Error fetching tasks by task configuration:', error);
            throw error;
        }
    }
}

export const participantTaskRepository = new ParticipantTaskRepository();
export default ParticipantTaskRepository;
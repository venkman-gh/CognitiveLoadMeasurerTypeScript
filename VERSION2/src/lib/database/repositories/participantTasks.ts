import { db } from '@/db';
import { participantTasks, participants, tasks, experiments, participantExperiments } from '@/db/schema';
import { eq } from 'drizzle-orm';
import { ParticipantTask } from '../models/participantTask';
import { randomUUID } from 'crypto';

class ParticipantTaskRepository {
    async getAll(): Promise<ParticipantTask[]> {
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
                participantCreatedAt: participants.createdAt,
                participantUpdateAt: participants.updateAt,
                taskId: tasks.id,
                taskNr: tasks.nr,
                taskDescription: tasks.description,
                taskHexBackgroundColor: tasks.hexBackgroundColor,
                taskRows: tasks.rows,
                taskColumns: tasks.columns,
                taskSolutionRow: tasks.solutionRow,
                taskSolutionColumn: tasks.solutionColumn,
                taskGridComplexityBaselineSize: tasks.gridComplexityBaselineSize,
                taskMunznerRankingCsv: tasks.munznerRankingCsv,
                taskSolutionShapeImageId: tasks.solutionShapeImageId,
                taskEnableAnimation: tasks.enableAnimation,
                taskComplexityScore: tasks.complexityScore,
                taskCreatedAt: tasks.createdAt,
                taskUpdateAt: tasks.updateAt,
                experimentId: experiments.id,
                experimentTitle: experiments.title,
                experimentDescription: experiments.description,
                experimentDebriefingDescription: experiments.debriefingDescription,
                experimentCreatedBy: experiments.createdBy,
                experimentIsCompleted: experiments.isCompleted,
                experimentRandomizeTasks: experiments.randomizeTasks,
                experimentGridComplexityBaselineSize: experiments.gridComplexityBaselineSize,
                experimentCreatedAt: experiments.createdAt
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
                    name: row.participantName,
                    createdAt: row.participantCreatedAt,
                    updateAt: row.participantUpdateAt
                },
                task: {
                    id: row.taskId,
                    nr: row.taskNr,
                    description: row.taskDescription,
                    hexBackgroundColor: row.taskHexBackgroundColor,
                    rows: row.taskRows,
                    columns: row.taskColumns,
                    solutionRow: row.taskSolutionRow,
                    solutionColumn: row.taskSolutionColumn,
                    gridComplexityBaselineSize: row.taskGridComplexityBaselineSize,
                    munznerRankingCsv: row.taskMunznerRankingCsv,
                    solutionShapeImageId: row.taskSolutionShapeImageId,
                    enableAnimation: row.taskEnableAnimation,
                    complexityScore: row.taskComplexityScore,
                    createdAt: row.taskCreatedAt,
                    updateAt: row.taskUpdateAt,
                    shapes: []
                },
                experiment: {
                    id: row.experimentId,
                    title: row.experimentTitle,
                    description: row.experimentDescription,
                    debriefingDescription: row.experimentDebriefingDescription,
                    createdBy: row.experimentCreatedBy,
                    isCompleted: row.experimentIsCompleted,
                    randomizeTasks: row.experimentRandomizeTasks,
                    gridComplexityBaselineSize: row.experimentGridComplexityBaselineSize,
                    createdAt: row.experimentCreatedAt
                }
            }));
        } catch (error) {
            console.error('Error fetching participant tasks:', error);
            throw error;
        }
    }

    async getById(id: string): Promise<ParticipantTask | null> {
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
                participantCreatedAt: participants.createdAt,
                participantUpdateAt: participants.updateAt,
                taskId: tasks.id,
                taskNr: tasks.nr,
                taskDescription: tasks.description,
                taskHexBackgroundColor: tasks.hexBackgroundColor,
                taskRows: tasks.rows,
                taskColumns: tasks.columns,
                taskSolutionRow: tasks.solutionRow,
                taskSolutionColumn: tasks.solutionColumn,
                taskGridComplexityBaselineSize: tasks.gridComplexityBaselineSize,
                taskMunznerRankingCsv: tasks.munznerRankingCsv,
                taskSolutionShapeImageId: tasks.solutionShapeImageId,
                taskEnableAnimation: tasks.enableAnimation,
                taskComplexityScore: tasks.complexityScore,
                taskCreatedAt: tasks.createdAt,
                taskUpdateAt: tasks.updateAt,
                experimentId: experiments.id,
                experimentTitle: experiments.title,
                experimentDescription: experiments.description,
                experimentDebriefingDescription: experiments.debriefingDescription,
                experimentCreatedBy: experiments.createdBy,
                experimentIsCompleted: experiments.isCompleted,
                experimentRandomizeTasks: experiments.randomizeTasks,
                experimentGridComplexityBaselineSize: experiments.gridComplexityBaselineSize,
                experimentCreatedAt: experiments.createdAt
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
                    name: row.participantName,
                    createdAt: row.participantCreatedAt,
                    updateAt: row.participantUpdateAt
                },
                task: {
                    id: row.taskId,
                    nr: row.taskNr,
                    description: row.taskDescription,
                    hexBackgroundColor: row.taskHexBackgroundColor,
                    rows: row.taskRows,
                    columns: row.taskColumns,
                    solutionRow: row.taskSolutionRow,
                    solutionColumn: row.taskSolutionColumn,
                    gridComplexityBaselineSize: row.taskGridComplexityBaselineSize,
                    munznerRankingCsv: row.taskMunznerRankingCsv,
                    solutionShapeImageId: row.taskSolutionShapeImageId,
                    enableAnimation: row.taskEnableAnimation,
                    complexityScore: row.taskComplexityScore,
                    createdAt: row.taskCreatedAt,
                    updateAt: row.taskUpdateAt,
                    shapes: []
                },
                experiment: {
                    id: row.experimentId,
                    title: row.experimentTitle,
                    description: row.experimentDescription,
                    debriefingDescription: row.experimentDebriefingDescription,
                    createdBy: row.experimentCreatedBy,
                    isCompleted: row.experimentIsCompleted,
                    randomizeTasks: row.experimentRandomizeTasks,
                    gridComplexityBaselineSize: row.experimentGridComplexityBaselineSize,
                    createdAt: row.experimentCreatedAt
                }
            };
        } catch (error) {
            console.error('Error fetching participant task by ID:', error);
            throw error;
        }
    }

    async create(participantTask: Omit<ParticipantTask, 'id' | 'createdAt' | 'updateAt' | 'participant' | 'task' | 'experiment'>): Promise<string> {
        try {
            const newId = randomUUID();
            const now = new Date().toISOString();

            await db.insert(participantTasks).values({
                id: newId,
                windowWidth: participantTask.windowWidth,
                windowHeight: participantTask.windowHeight,
                dateTime: participantTask.dateTime,
                duration: participantTask.duration,
                nrOfClicks: participantTask.nrOfClicks,
                participantId: participantTask.participantId,
                participantExperimentId: participantTask.participantExperimentId,
                taskConfigurationId: participantTask.taskConfigurationId,
                participantTaskRecordedDataId: participantTask.participantTaskRecordedDataId,
                createdAt: now,
                updateAt: now
            });

            return newId;
        } catch (error) {
            console.error('Error creating participant task:', error);
            throw error;
        }
    }

    async update(id: string, participantTask: Partial<Omit<ParticipantTask, 'id' | 'createdAt' | 'participant' | 'task' | 'experiment'>>): Promise<boolean> {
        try {
            const updates: Record<string, unknown> = {
                updateAt: new Date().toISOString()
            };

            if (participantTask.windowWidth !== undefined) updates.windowWidth = participantTask.windowWidth;
            if (participantTask.windowHeight !== undefined) updates.windowHeight = participantTask.windowHeight;
            if (participantTask.dateTime !== undefined) updates.dateTime = participantTask.dateTime;
            if (participantTask.duration !== undefined) updates.duration = participantTask.duration;
            if (participantTask.nrOfClicks !== undefined) updates.nrOfClicks = participantTask.nrOfClicks;
            if (participantTask.participantId !== undefined) updates.participantId = participantTask.participantId;
            if (participantTask.participantExperimentId !== undefined) updates.participantExperimentId = participantTask.participantExperimentId;
            if (participantTask.taskConfigurationId !== undefined) updates.taskConfigurationId = participantTask.taskConfigurationId;
            if (participantTask.participantTaskRecordedDataId !== undefined) updates.participantTaskRecordedDataId = participantTask.participantTaskRecordedDataId;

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
}

export const participantTaskRepository = new ParticipantTaskRepository();
export default ParticipantTaskRepository;
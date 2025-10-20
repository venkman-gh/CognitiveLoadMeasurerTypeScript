import { db } from '@/db';
import { tasks, shapeImages, experimentTasks, taskConfigurationShapeImages, experiments } from '@/db/schema';
import { eq, count } from 'drizzle-orm';
import { Task, TaskWithCounts, TaskWithShapeImage, TaskWithDetails, TaskSummary } from '../models/task';
import { randomUUID } from 'crypto';

class TaskRepository {
    async getAll(): Promise<Task[]> {
        try {
            const data = await db.select().from(tasks).orderBy(tasks.createdAt);
            return data;
        } catch (error) {
            console.error('Error fetching tasks:', error);
            throw error;
        }
    }

    async getAllWithCounts(): Promise<TaskWithCounts[]> {
        try {
            const data = await db.select({
                id: tasks.id,
                nr: tasks.nr,
                description: tasks.description,
                hexBackgroundColor: tasks.hexBackgroundColor,
                rows: tasks.rows,
                columns: tasks.columns,
                solutionRow: tasks.solutionRow,
                solutionColumn: tasks.solutionColumn,
                gridComplexityBaselineSize: tasks.gridComplexityBaselineSize,
                munznerRankingCsv: tasks.munznerRankingCsv,
                solutionShapeImageId: tasks.solutionShapeImageId,
                enableAnimation: tasks.enableAnimation,
                complexityScore: tasks.complexityScore,
                createdAt: tasks.createdAt,
                updateAt: tasks.updateAt,
                experimentCount: count(experimentTasks.experimentId),
                participantCount: count(), // Would need to join through participant tasks
                shapeImageCount: count(taskConfigurationShapeImages.shapeImageId)
            })
                .from(tasks)
                .leftJoin(experimentTasks, eq(tasks.id, experimentTasks.taskConfigurationId))
                .leftJoin(taskConfigurationShapeImages, eq(tasks.id, taskConfigurationShapeImages.taskConfigurationId))
                .groupBy(tasks.id)
                .orderBy(tasks.complexityScore);

            return data;
        } catch (error) {
            console.error('Error fetching tasks with counts:', error);
            throw error;
        }
    }

    async getAllWithShapeImages(): Promise<TaskWithShapeImage[]> {
        try {
            const data = await db.select({
                id: tasks.id,
                nr: tasks.nr,
                description: tasks.description,
                hexBackgroundColor: tasks.hexBackgroundColor,
                rows: tasks.rows,
                columns: tasks.columns,
                solutionRow: tasks.solutionRow,
                solutionColumn: tasks.solutionColumn,
                gridComplexityBaselineSize: tasks.gridComplexityBaselineSize,
                munznerRankingCsv: tasks.munznerRankingCsv,
                solutionShapeImageId: tasks.solutionShapeImageId,
                enableAnimation: tasks.enableAnimation,
                complexityScore: tasks.complexityScore,
                createdAt: tasks.createdAt,
                updateAt: tasks.updateAt,
                shapeImageId: shapeImages.id,
                shapeImageFileName: shapeImages.fileName,
                shapeImageFileExtension: shapeImages.fileExtension
            })
                .from(tasks)
                .innerJoin(shapeImages, eq(tasks.solutionShapeImageId, shapeImages.id))
                .orderBy(tasks.nr);

            return data.map(row => ({
                id: row.id,
                nr: row.nr,
                description: row.description,
                hexBackgroundColor: row.hexBackgroundColor,
                rows: row.rows,
                columns: row.columns,
                solutionRow: row.solutionRow,
                solutionColumn: row.solutionColumn,
                gridComplexityBaselineSize: row.gridComplexityBaselineSize,
                munznerRankingCsv: row.munznerRankingCsv,
                solutionShapeImageId: row.solutionShapeImageId,
                enableAnimation: row.enableAnimation,
                complexityScore: row.complexityScore,
                createdAt: row.createdAt,
                updateAt: row.updateAt,
                shapeImage: {
                    id: row.shapeImageId,
                    fileName: row.shapeImageFileName,
                    fileExtension: row.shapeImageFileExtension
                }
            }));
        } catch (error) {
            console.error('Error fetching tasks with shape images:', error);
            throw error;
        }
    }

    async getSummaries(): Promise<TaskSummary[]> {
        try {
            const data = await db.select({
                id: tasks.id,
                nr: tasks.nr,
                description: tasks.description,
                complexityScore: tasks.complexityScore,
                experimentCount: count(experimentTasks.experimentId)
            })
                .from(tasks)
                .leftJoin(experimentTasks, eq(tasks.id, experimentTasks.taskConfigurationId))
                .groupBy(tasks.id)
                .orderBy(tasks.complexityScore);

            return data.map(row => ({
                id: row.id,
                nr: row.nr,
                description: row.description,
                complexityScore: row.complexityScore,
                experimentCount: row.experimentCount,
                averagePerformance: undefined // Would need participant task data
            }));
        } catch (error) {
            console.error('Error fetching task summaries:', error);
            throw error;
        }
    }

    async getById(id: string): Promise<Task | null> {
        try {
            const data = await db.select().from(tasks).where(eq(tasks.id, id)).limit(1);
            return data[0] || null;
        } catch (error) {
            console.error('Error fetching task by ID:', error);
            throw error;
        }
    }

    async getByIdWithDetails(id: string): Promise<TaskWithDetails | null> {
        try {
            // Get task with shape image and counts
            const taskData = await db.select({
                id: tasks.id,
                nr: tasks.nr,
                description: tasks.description,
                hexBackgroundColor: tasks.hexBackgroundColor,
                rows: tasks.rows,
                columns: tasks.columns,
                solutionRow: tasks.solutionRow,
                solutionColumn: tasks.solutionColumn,
                gridComplexityBaselineSize: tasks.gridComplexityBaselineSize,
                munznerRankingCsv: tasks.munznerRankingCsv,
                solutionShapeImageId: tasks.solutionShapeImageId,
                enableAnimation: tasks.enableAnimation,
                complexityScore: tasks.complexityScore,
                createdAt: tasks.createdAt,
                updateAt: tasks.updateAt,
                experimentCount: count(experimentTasks.experimentId),
                shapeImageCount: count(taskConfigurationShapeImages.shapeImageId),
                shapeImageId: shapeImages.id,
                shapeImageFileName: shapeImages.fileName,
                shapeImageFileExtension: shapeImages.fileExtension
            })
                .from(tasks)
                .leftJoin(experimentTasks, eq(tasks.id, experimentTasks.taskConfigurationId))
                .leftJoin(taskConfigurationShapeImages, eq(tasks.id, taskConfigurationShapeImages.taskConfigurationId))
                .leftJoin(shapeImages, eq(tasks.solutionShapeImageId, shapeImages.id))
                .where(eq(tasks.id, id))
                .groupBy(tasks.id, shapeImages.id)
                .limit(1);

            if (!taskData[0]) return null;

            // Get experiments using this task
            const experimentsData = await db.select({
                id: experiments.id,
                title: experiments.title
            })
                .from(experimentTasks)
                .innerJoin(experiments, eq(experimentTasks.experimentId, experiments.id))
                .where(eq(experimentTasks.taskConfigurationId, id))
                .orderBy(experiments.title);

            const task = taskData[0];
            return {
                id: task.id,
                nr: task.nr,
                description: task.description,
                hexBackgroundColor: task.hexBackgroundColor,
                rows: task.rows,
                columns: task.columns,
                solutionRow: task.solutionRow,
                solutionColumn: task.solutionColumn,
                gridComplexityBaselineSize: task.gridComplexityBaselineSize,
                munznerRankingCsv: task.munznerRankingCsv,
                solutionShapeImageId: task.solutionShapeImageId,
                enableAnimation: task.enableAnimation,
                complexityScore: task.complexityScore,
                createdAt: task.createdAt,
                updateAt: task.updateAt,
                experimentCount: task.experimentCount,
                participantCount: 0, // Would need participant task data
                shapeImageCount: task.shapeImageCount,
                shapeImage: task.shapeImageId ? {
                    id: task.shapeImageId,
                    fileName: task.shapeImageFileName!,
                    fileExtension: task.shapeImageFileExtension!
                } : {
                    id: '',
                    fileName: '',
                    fileExtension: ''
                },
                experiments: experimentsData
            };
        } catch (error) {
            console.error('Error fetching task with details by ID:', error);
            throw error;
        }
    }

    async create(task: Omit<Task, 'id' | 'createdAt' | 'updateAt'>): Promise<string> {
        try {
            const newId = randomUUID();
            const now = new Date().toISOString();

            await db.insert(tasks).values({
                id: newId,
                ...task,
                createdAt: now,
                updateAt: now
            });

            return newId;
        } catch (error) {
            console.error('Error creating task:', error);
            throw error;
        }
    }

    async update(id: string, task: Partial<Task>): Promise<boolean> {
        try {
            const updates = {
                ...task,
                updateAt: new Date().toISOString()
            };
            delete updates.id;
            delete updates.createdAt;

            const result = await db.update(tasks)
                .set(updates)
                .where(eq(tasks.id, id));

            return result.changes > 0;
        } catch (error) {
            console.error('Error updating task:', error);
            throw error;
        }
    }

    async delete(id: string): Promise<boolean> {
        try {
            const result = await db.delete(tasks).where(eq(tasks.id, id));
            return result.changes > 0;
        } catch (error) {
            console.error('Error deleting task:', error);
            throw error;
        }
    }

    async getByComplexityRange(minScore: number, maxScore: number): Promise<Task[]> {
        try {
            // Note: Would need to implement range filtering with Drizzle
            const data = await db.select()
                .from(tasks)
                .orderBy(tasks.complexityScore);

            // Filter in memory for now - in production would use proper SQL filtering
            return data.filter(task =>
                task.complexityScore >= minScore && task.complexityScore <= maxScore
            );
        } catch (error) {
            console.error('Error fetching tasks by complexity range:', error);
            throw error;
        }
    }

    async getTaskExperiments(taskId: string) {
        try {
            const data = await db.select({
                id: experiments.id,
                title: experiments.title,
                description: experiments.description,
                isCompleted: experiments.isCompleted,
                createdAt: experiments.createdAt
            })
                .from(experimentTasks)
                .innerJoin(experiments, eq(experimentTasks.experimentId, experiments.id))
                .where(eq(experimentTasks.taskConfigurationId, taskId))
                .orderBy(experiments.createdAt);

            return data;
        } catch (error) {
            console.error('Error fetching task experiments:', error);
            throw error;
        }
    }
}

export const taskRepository = new TaskRepository();
export default TaskRepository;
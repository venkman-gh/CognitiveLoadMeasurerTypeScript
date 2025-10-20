import { db } from '@/db';
import { experiments, experimentTasks, researchers, participantExperiments } from '@/db/schema';
import { eq, count, and } from 'drizzle-orm';
import { Experiment, ExperimentWithCounts, ExperimentWithResearcher } from '../models/experiment';
import { randomUUID } from 'crypto';

class ExperimentRepository {
    async getAll(): Promise<Experiment[]> {
        try {
            const data = await db.select().from(experiments).orderBy(experiments.createdAt);
            return data;
        } catch (error) {
            console.error('Error fetching experiments:', error);
            throw error;
        }
    }

    async getAllWithCounts(): Promise<ExperimentWithCounts[]> {
        try {
            // Get experiments with task and participant counts
            const data = await db.select({
                id: experiments.id,
                title: experiments.title,
                description: experiments.description,
                debriefingDescription: experiments.debriefingDescription,
                createdBy: experiments.createdBy,
                isCompleted: experiments.isCompleted,
                randomizeTasks: experiments.randomizeTasks,
                gridComplexityBaselineSize: experiments.gridComplexityBaselineSize,
                createdAt: experiments.createdAt,
                taskCount: count(experimentTasks.id), // Count from junction table
                participantCount: count(participantExperiments.id) // Count from junction table
            })
                .from(experiments)
                .leftJoin(experimentTasks, eq(experiments.id, experimentTasks.experimentId))
                .leftJoin(participantExperiments, eq(experiments.id, participantExperiments.experimentId))
                .groupBy(experiments.id)
                .orderBy(experiments.createdAt);

            return data;
        } catch (error) {
            console.error('Error fetching experiments with counts:', error);
            throw error;
        }
    }

    async getAllWithResearcher(): Promise<ExperimentWithResearcher[]> {
        try {
            const data = await db.select({
                id: experiments.id,
                title: experiments.title,
                description: experiments.description,
                debriefingDescription: experiments.debriefingDescription,
                createdBy: experiments.createdBy,
                isCompleted: experiments.isCompleted,
                randomizeTasks: experiments.randomizeTasks,
                gridComplexityBaselineSize: experiments.gridComplexityBaselineSize,
                createdAt: experiments.createdAt,
                taskCount: count(experimentTasks.id), // Count from junction table
                participantCount: count(participantExperiments.id),
                researcherId: researchers.id,
                researcherFirstName: researchers.firstName,
                researcherLastName: researchers.lastName
            })
                .from(experiments)
                .innerJoin(researchers, eq(experiments.createdBy, researchers.id)) // Use innerJoin to ensure researcher exists
                .leftJoin(experimentTasks, eq(experiments.id, experimentTasks.experimentId))
                .leftJoin(participantExperiments, eq(experiments.id, participantExperiments.experimentId))
                .groupBy(experiments.id, researchers.id)
                .orderBy(experiments.createdAt);

            // Transform the data to match the interface
            return data.map(row => ({
                id: row.id,
                title: row.title,
                description: row.description,
                debriefingDescription: row.debriefingDescription,
                createdBy: row.createdBy,
                isCompleted: row.isCompleted,
                randomizeTasks: row.randomizeTasks,
                gridComplexityBaselineSize: row.gridComplexityBaselineSize,
                createdAt: row.createdAt,
                taskCount: row.taskCount,
                participantCount: row.participantCount,
                researcher: {
                    id: row.researcherId,
                    firstName: row.researcherFirstName,
                    lastName: row.researcherLastName,
                    email: `${row.researcherFirstName}@example.com`, // Placeholder email
                    institution: 'Not specified' // Placeholder institution
                }
            }));
        } catch (error) {
            console.error('Error fetching experiments with researchers:', error);
            throw error;
        }
    }

    async getById(id: string): Promise<Experiment | null> {
        try {
            const data = await db.select().from(experiments).where(eq(experiments.id, id)).limit(1);
            return data[0] || null;
        } catch (error) {
            console.error('Error fetching experiment by ID:', error);
            throw error;
        }
    }

    async getByIdWithCounts(id: string): Promise<ExperimentWithCounts | null> {
        try {
            const data = await db.select({
                id: experiments.id,
                title: experiments.title,
                description: experiments.description,
                debriefingDescription: experiments.debriefingDescription,
                createdBy: experiments.createdBy,
                isCompleted: experiments.isCompleted,
                randomizeTasks: experiments.randomizeTasks,
                gridComplexityBaselineSize: experiments.gridComplexityBaselineSize,
                createdAt: experiments.createdAt,
                taskCount: count(experimentTasks.id),
                participantCount: count(participantExperiments.id)
            })
                .from(experiments)
                .leftJoin(experimentTasks, eq(experiments.id, experimentTasks.experimentId))
                .leftJoin(participantExperiments, eq(experiments.id, participantExperiments.experimentId))
                .where(eq(experiments.id, id))
                .groupBy(experiments.id)
                .limit(1);

            return data[0] || null;
        } catch (error) {
            console.error('Error fetching experiment with counts by ID:', error);
            throw error;
        }
    }

    async create(experiment: Omit<Experiment, 'id' | 'createdAt'>): Promise<string> {
        try {
            const now = new Date().toISOString();
            const newId = randomUUID();
            const result = await db.insert(experiments).values({
                id: newId,
                title: experiment.title,
                description: experiment.description,
                debriefingDescription: experiment.debriefingDescription,
                createdBy: experiment.createdBy,
                isCompleted: experiment.isCompleted,
                randomizeTasks: experiment.randomizeTasks,
                gridComplexityBaselineSize: experiment.gridComplexityBaselineSize,
                createdAt: now,
                updateAt: now
            }).returning({ id: experiments.id });
            return result[0].id;
        } catch (error) {
            console.error('Error creating experiment:', error);
            throw error;
        }
    }

    async update(id: string, experiment: Partial<Experiment>): Promise<boolean> {
        try {
            const updates = {
                ...experiment,
                updateAt: new Date().toISOString()
            };
            delete updates.id; // Don't update the ID
            delete updates.createdAt; // Don't update creation time

            const result = await db.update(experiments)
                .set(updates)
                .where(eq(experiments.id, id));

            return result.changes > 0;
        } catch (error) {
            console.error('Error updating experiment:', error);
            throw error;
        }
    }

    async delete(id: string): Promise<boolean> {
        try {
            const result = await db.delete(experiments).where(eq(experiments.id, id));
            return result.changes > 0;
        } catch (error) {
            console.error('Error deleting experiment:', error);
            throw error;
        }
    }

    // Method to add a task to an experiment
    async addTaskToExperiment(experimentId: string, taskId: string): Promise<boolean> {
        try {
            const now = new Date().toISOString();
            await db.insert(experimentTasks).values({
                id: randomUUID(),
                experimentId,
                taskConfigurationId: taskId,
                createdAt: now,
                updateAt: now
            });
            return true;
        } catch (error) {
            console.error('Error adding task to experiment:', error);
            throw error;
        }
    }

    // Method to remove a task from an experiment
    async removeTaskFromExperiment(experimentId: string, taskId: string): Promise<boolean> {
        try {
            const result = await db.delete(experimentTasks)
                .where(and(
                    eq(experimentTasks.experimentId, experimentId),
                    eq(experimentTasks.taskConfigurationId, taskId)
                ));

            return result.changes > 0;
        } catch (error) {
            console.error('Error removing task from experiment:', error);
            throw error;
        }
    }

    // Method to get all tasks for an experiment
    async getExperimentTasks(experimentId: string): Promise<{ taskId: string }[]> {
        try {
            const data = await db.select({
                taskId: experimentTasks.taskConfigurationId,
                // Add other task fields if you have a tasks table
                // taskName: tasks.name,
                // taskDescription: tasks.description,
            })
                .from(experimentTasks)
                // .leftJoin(tasks, eq(experimentTasks.taskConfigurationId, tasks.id)) // Uncomment if you have a tasks table
                .where(eq(experimentTasks.experimentId, experimentId));

            return data;
        } catch (error) {
            console.error('Error fetching experiment tasks:', error);
            throw error;
        }
    }
}

export const experimentRepository = new ExperimentRepository();
export default ExperimentRepository;
export type { Experiment, ExperimentWithCounts, ExperimentWithResearcher } from '../models/experiment';
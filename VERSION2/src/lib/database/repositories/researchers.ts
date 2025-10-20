import { db } from '@/db';
import { researchers, experiments } from '@/db/schema';
import { eq, count } from 'drizzle-orm';
import { Researcher, ResearcherWithCounts, ResearcherSummary } from '../models/researcher';
import { randomUUID } from 'crypto';

export class ResearcherRepository {
    async getAll(): Promise<Researcher[]> {
        try {
            const data = await db.select().from(researchers).orderBy(researchers.createdAt);
            return data;
        } catch (error) {
            console.error('Error fetching researchers:', error);
            throw error;
        }
    }

    async getAllWithCounts(): Promise<ResearcherWithCounts[]> {
        try {
            const data = await db.select({
                id: researchers.id,
                firstName: researchers.firstName,
                lastName: researchers.lastName,
                createdAt: researchers.createdAt,
                updateAt: researchers.updateAt,
                experimentCount: count(experiments.id)
            })
                .from(researchers)
                .leftJoin(experiments, eq(researchers.id, experiments.createdBy))
                .groupBy(researchers.id)
                .orderBy(researchers.createdAt);

            return data;
        } catch (error) {
            console.error('Error fetching researchers with counts:', error);
            throw error;
        }
    }

    async getSummaries(): Promise<ResearcherSummary[]> {
        try {
            const data = await db.select({
                id: researchers.id,
                firstName: researchers.firstName,
                lastName: researchers.lastName,
                totalExperiments: count(experiments.id)
            })
                .from(researchers)
                .leftJoin(experiments, eq(researchers.id, experiments.createdBy))
                .groupBy(researchers.id)
                .orderBy(researchers.firstName);

            // Transform the data to match the interface
            return data.map(row => ({
                id: row.id,
                fullName: `${row.firstName} ${row.lastName}`,
                firstName: row.firstName,
                lastName: row.lastName,
                experimentCount: row.totalExperiments,
                completedExperiments: 0, // Would need separate query for accurate count
                activeExperiments: row.totalExperiments
            }));
        } catch (error) {
            console.error('Error fetching researcher summaries:', error);
            throw error;
        }
    }

    async getById(id: string): Promise<Researcher | null> {
        try {
            const data = await db.select().from(researchers).where(eq(researchers.id, id)).limit(1);
            return data[0] || null;
        } catch (error) {
            console.error('Error fetching researcher by ID:', error);
            throw error;
        }
    }

    async getByIdWithCounts(id: string): Promise<ResearcherWithCounts | null> {
        try {
            const data = await db.select({
                id: researchers.id,
                firstName: researchers.firstName,
                lastName: researchers.lastName,
                createdAt: researchers.createdAt,
                updateAt: researchers.updateAt,
                experimentCount: count(experiments.id)
            })
                .from(researchers)
                .leftJoin(experiments, eq(researchers.id, experiments.createdBy))
                .where(eq(researchers.id, id))
                .groupBy(researchers.id)
                .limit(1);

            return data[0] || null;
        } catch (error) {
            console.error('Error fetching researcher with counts by ID:', error);
            throw error;
        }
    }

    async create(researcher: Omit<Researcher, 'id' | 'createdAt' | 'updateAt'>): Promise<string> {
        try {
            const newId = randomUUID();
            const now = new Date().toISOString();

            await db.insert(researchers).values({
                id: newId,
                ...researcher,
                createdAt: now,
                updateAt: now
            });

            return newId;
        } catch (error) {
            console.error('Error creating researcher:', error);
            throw error;
        }
    }

    async update(id: string, researcher: Partial<Researcher>): Promise<boolean> {
        try {
            const updates = {
                ...researcher,
                updateAt: new Date().toISOString()
            };
            delete updates.id;
            delete updates.createdAt;

            const result = await db.update(researchers)
                .set(updates)
                .where(eq(researchers.id, id));

            return result.changes > 0;
        } catch (error) {
            console.error('Error updating researcher:', error);
            throw error;
        }
    }

    async delete(id: string): Promise<boolean> {
        try {
            const result = await db.delete(researchers).where(eq(researchers.id, id));
            return result.changes > 0;
        } catch (error) {
            console.error('Error deleting researcher:', error);
            throw error;
        }
    }

    async getExperiments(researcherId: string) {
        try {
            const data = await db.select()
                .from(experiments)
                .where(eq(experiments.createdBy, researcherId))
                .orderBy(experiments.createdAt);

            return data;
        } catch (error) {
            console.error('Error fetching researcher experiments:', error);
            throw error;
        }
    }
}

export const researcherRepository = new ResearcherRepository();
export default ResearcherRepository;
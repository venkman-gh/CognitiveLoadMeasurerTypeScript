import { db } from '@/db';
import { shapeImages, tasks, taskConfigurationShapeImages } from '@/db/schema';
import { eq, count } from 'drizzle-orm';
import { ShapeImage, ShapeImageWithCounts, ShapeImageSummary } from '../models/shapeImage';
import { randomUUID } from 'crypto';

export class ShapeImageRepository {
    async getAll(): Promise<ShapeImage[]> {
        try {
            const data = await db.select()
                .from(shapeImages)
                .orderBy(shapeImages.fileName);

            return data.map(row => ({
                id: row.id,
                fileName: row.fileName,
                fileExtension: row.fileExtension,
                data: Buffer.from(row.data as Uint8Array).toString('base64'),
                createdAt: row.createdAt,
                // Quintin 18-10-2025: renamed updatedAt to updateAt to maintain consistency
                updateAt: row.updateAt
            }));
        } catch (error) {
            console.error('Error fetching shape images:', error);
            throw error;
        }
    }

    async getSummaries(): Promise<ShapeImageSummary[]> {
        try {
            const data = await db.select({
                id: shapeImages.id,
                fileName: shapeImages.fileName,
                fileExtension: shapeImages.fileExtension,
                taskCount: count(tasks.id),
                configurationCount: count(taskConfigurationShapeImages.id)
            })
                .from(shapeImages)
                .leftJoin(tasks, eq(shapeImages.id, tasks.solutionShapeImageId))
                .leftJoin(taskConfigurationShapeImages, eq(shapeImages.id, taskConfigurationShapeImages.shapeImageId))
                .groupBy(shapeImages.id)
                .orderBy(shapeImages.fileName);

            return data.map(row => ({
                id: row.id,
                fileName: row.fileName,
                fileExtension: row.fileExtension,
                fileSize: 0, // Would need to calculate from blob
                taskCount: row.taskCount,
                usageCount: row.taskCount + row.configurationCount
            }));
        } catch (error) {
            console.error('Error fetching shape image summaries:', error);
            throw error;
        }
    }

    async getById(id: string): Promise<ShapeImage | null> {
        try {
            const data = await db.select().from(shapeImages).where(eq(shapeImages.id, id)).limit(1);
            return data[0] as ShapeImage || null;
        } catch (error) {
            console.error('Error fetching shape image by ID:', error);
            throw error;
        }
    }

    async getByIdWithoutData(id: string): Promise<Omit<ShapeImage, 'data'> | null> {
        try {
            const data = await db.select({
                id: shapeImages.id,
                fileName: shapeImages.fileName,
                fileExtension: shapeImages.fileExtension,
                createdAt: shapeImages.createdAt,
                updateAt: shapeImages.updateAt
            }).from(shapeImages).where(eq(shapeImages.id, id)).limit(1);

            return data[0] || null;
        } catch (error) {
            console.error('Error fetching shape image metadata by ID:', error);
            throw error;
        }
    }

    async create(shapeImage: Omit<ShapeImage, 'id' | 'createdAt' | 'updateAt'>): Promise<ShapeImage> {
        try {
            const newId = randomUUID().toUpperCase();
            const now = new Date().toISOString();

            // Convert base64 string to Uint8Array for database storage
            const dataBuffer = Buffer.from(shapeImage.data, 'base64');

            await db.insert(shapeImages).values({
                id: newId,
                fileName: shapeImage.fileName,
                fileExtension: shapeImage.fileExtension,
                data: dataBuffer,
                createdAt: now,
                updateAt: now
            });

            // Return the full ShapeImage object
            return {
                id: newId,
                fileName: shapeImage.fileName,
                fileExtension: shapeImage.fileExtension,
                data: shapeImage.data, // Keep original base64 data
                createdAt: now,
                updateAt: now
            };
        } catch (error) {
            console.error('Error creating shape image:', error);
            throw error;
        }
    }

    async update(id: string, shapeImage: Partial<ShapeImage>): Promise<ShapeImage | null> {
        try {
            const updates: Record<string, unknown> = {
                updateAt: new Date().toISOString(),
            };

            if (shapeImage.fileName !== undefined) {
                updates.fileName = shapeImage.fileName.trim();
            }

            if (shapeImage.fileExtension !== undefined) {
                updates.fileExtension = shapeImage.fileExtension;
            }

            if (shapeImage.data !== undefined) {
                try {
                    updates.data = Buffer.from(shapeImage.data, 'base64');
                } catch {
                    throw new Error('Invalid base64 SVG data');
                }
            }

            await db
                .update(shapeImages)
                .set(updates)
                .where(eq(shapeImages.id, id));

            const updatedRows = await db
                .select()
                .from(shapeImages)
                .where(eq(shapeImages.id, id))
                .limit(1);

            if (updatedRows.length === 0) return null;

            const row = updatedRows[0];
            return {
                id: row.id,
                fileName: row.fileName,
                fileExtension: row.fileExtension,
                data: Buffer.from(row.data as Uint8Array).toString('base64'),
                createdAt: row.createdAt,
                updateAt: row.updateAt,
            };
        } catch (error) {
            console.error('Error updating shape image:', error);
            throw error;
        }
    }



    async delete(id: string): Promise<boolean> {
        try {
            const result = await db.delete(shapeImages).where(eq(shapeImages.id, id));
            return result.changes > 0;
        } catch (error) {
            console.error('Error deleting shape image:', error);
            throw error;
        }
    }

    async getImageData(id: string): Promise<Uint8Array | null> {
        try {
            const data = await db.select({
                data: shapeImages.data
            }).from(shapeImages).where(eq(shapeImages.id, id)).limit(1);

            return data[0]?.data as Uint8Array || null;
        } catch (error) {
            console.error('Error fetching shape image data by ID:', error);
            throw error;
        }
    }

    // async findByFileName(fileName: string): Promise<ShapeImageWithCounts[]> {
    //     try {
    //         // Note: Would need proper search implementation
    //         const data = await db.select({
    //             id: shapeImages.id,
    //             fileName: shapeImages.fileName,
    //             fileExtension: shapeImages.fileExtension,
    //             createdAt: shapeImages.createdAt,
    //             updateAt: shapeImages.updateAt,
    //             taskCount: count(tasks.id),
    //             configurationCount: count(taskConfigurationShapeImages.id)
    //         })
    //             .from(shapeImages)
    //             .leftJoin(tasks, eq(shapeImages.id, tasks.solutionShapeImageId))
    //             .leftJoin(taskConfigurationShapeImages, eq(shapeImages.id, taskConfigurationShapeImages.shapeImageId))
    //             .where(eq(shapeImages.fileName, fileName)) // Exact match for now
    //             .groupBy(shapeImages.id)
    //             .orderBy(shapeImages.fileName);

    //         return data.map(row => ({
    //             ...row,
    //             fileSize: 0
    //         }));
    //     } catch (error) {
    //         console.error('Error searching shape images by filename:', error);
    //         throw error;
    //     }
    // }

    async getUnusedImages(): Promise<ShapeImageWithCounts[]> {
        try {
            const data = await db.select({
                id: shapeImages.id,
                fileName: shapeImages.fileName,
                fileExtension: shapeImages.fileExtension,
                data: shapeImages.data,
                createdAt: shapeImages.createdAt,
                updateAt: shapeImages.updateAt,
                taskCount: count(tasks.id),
                configurationCount: count(taskConfigurationShapeImages.id)
            })
                .from(shapeImages)
                .leftJoin(tasks, eq(shapeImages.id, tasks.solutionShapeImageId))
                .leftJoin(taskConfigurationShapeImages, eq(shapeImages.id, taskConfigurationShapeImages.shapeImageId))
                .groupBy(shapeImages.id)
                .orderBy(shapeImages.fileName);

            // Filter out images that are used and add fileSize
            return data
                .filter(image => image.taskCount === 0 && image.configurationCount === 0)
                .map(row => ({
                    ...row,
                    data: Buffer.from(row.data as Uint8Array).toString('base64'),
                    fileSize: 0
                }));
        } catch (error) {
            console.error('Error fetching unused shape images:', error);
            throw error;
        }
    }
}

export const shapeImageRepository = new ShapeImageRepository();
export default ShapeImageRepository;
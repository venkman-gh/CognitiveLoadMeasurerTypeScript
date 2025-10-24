import { NextResponse } from 'next/server';
import { taskRepository } from '@/lib/database/repositories';
import { randomUUID } from 'crypto';
import { db } from '@/db';
import { taskConfigurationShapeImages } from '@/db/schema';
import type { MunznerRanking } from '@/types';

interface ShapeData {
    id: string;
    shapeImageId: string;
    rotationSpeed?: number;
    rotateClockwise?: boolean;
    useOrbit?: boolean;
}

export async function POST(request: Request) {
    try {
        const body = await request.json();

        // Validate required fields
        if (
            !body.description ||
            !body.munznerRankingCsv ||
            !body.shapes ||
            body.shapes.length < 2 ||
            !body.solutionShapeId
        ) {
            return NextResponse.json(
                { error: 'Missing required fields' },
                { status: 400 }
            );
        }

        // Find solution shape
        const solutionShape = body.shapes.find(
            (s: ShapeData) => s.id === body.solutionShapeId
        );
        if (!solutionShape) {
            return NextResponse.json(
                { error: 'Solution shape not found' },
                { status: 400 }
            );
        }

        // Calculate complexity score using the formula:
        // 0.4 * gridComplexity + 0.3 * positionComplexity + 0.3 * encodingComplexity
        // 1) gridComplexity = (rows * columns) / maxGridComplexitySize
        //    We'll use provided gridComplexityBaselineSize if present, else default to rows*columns
        const maxGridComplexitySize = body.gridComplexityBaselineSize || Math.max(body.rows * body.columns, 1);
        const gridSize = body.rows * body.columns;
        const gridComplexity = gridSize / maxGridComplexitySize;

        // 2) positionComplexity: normalized distance of solution cell from center
        const centerRow = (body.rows - 1) / 2.0;
        const centerCol = (body.columns - 1) / 2.0;
        const distanceFromCenter = Math.sqrt(
            Math.pow(body.solutionRow - centerRow, 2) + Math.pow(body.solutionColumn - centerCol, 2)
        );
        const maxDistance = Math.sqrt(Math.pow(centerRow, 2) + Math.pow(centerCol, 2));
        const positionComplexity = maxDistance > 0 ? distanceFromCenter / maxDistance : 0;

        // 3) encodingComplexity: average rank normalized to max rank
        // Map each Munzner ranking to its effectiveness rank (as specified)
        const munznerRankMap: Record<string, number> = {
            "Position on common scale": 1,
            "Spatial Region": 1,
            "Position on unaligned scale": 2,
            "Color Hue": 2,
            "Length (1D)": 3,
            "Motion": 3,
            "Tilt / Angle": 4,
            "Shape": 4,
            "Area (2D size)": 5,
            "Depth (3D position)": 6,
            "Color luminance": 7,
            "Color saturation": 8,
            "Curvature": 9,
            "Volume (3D size)": 10
        };

        const selectedRankings: MunznerRanking[] = (body.munznerRankingCsv || '')
            .split(',')
            .map((s: string) => s.trim())
            .filter(Boolean) as MunznerRanking[];
        const maxRank = 10; // Highest rank value
        const ranks = selectedRankings.map(r => munznerRankMap[r] || 0); // fallback 0 for unknown
        const averageRank = ranks.length > 0 ? ranks.reduce((a, b) => a + b, 0) / ranks.length : 0;
        const encodingComplexity = maxRank > 0 ? averageRank / maxRank : 0;

        const complexityScore = 0.4 * gridComplexity + 0.3 * positionComplexity + 0.3 * encodingComplexity;

        // Create task
        const now = new Date().toISOString();

        const task = await taskRepository.create({
            nr: '0', // Auto-generated placeholder, not used in UI
            description: body.description,
            hexBackgroundColor: body.hexBackgroundColor,
            rows: body.rows,
            columns: body.columns,
            solutionRow: body.solutionRow,
            solutionColumn: body.solutionColumn,
            gridComplexityBaselineSize: 5, // Default value
            munznerRankingCsv: body.munznerRankingCsv,
            solutionShapeImageId: solutionShape.shapeImageId,
            enableAnimation: body.enableAnimation ? 1 : 0,
            complexityScore,
        });

        if (!task) {
            throw new Error('Failed to create task');
        }

        // Add shapes to taskConfigurationShapeImages (excluding solution shape)
        const otherShapes = body.shapes.filter(
            (s: ShapeData) => s.id !== body.solutionShapeId
        );

        for (const shape of otherShapes) {
            await db.insert(taskConfigurationShapeImages).values({
                id: randomUUID(),
                taskConfigurationId: task.id,
                shapeImageId: shape.shapeImageId,
                rotationSpeed: shape.rotationSpeed ?? 0,
                rotateClockwise: shape.rotateClockwise ? 1 : 0,
                useOrbit: shape.useOrbit ? 1 : 0,
                createdAt: now,
                updateAt: now,
            });
        }

        // Fetch the complete task with shapes
        const taskWithShapes = await taskRepository.getByIdWithShapes(task.id);

        return NextResponse.json(taskWithShapes);
    } catch (error) {
        console.error('Error creating task:', error);
        return NextResponse.json(
            { error: 'Internal server error' },
            { status: 500 }
        );
    }
}

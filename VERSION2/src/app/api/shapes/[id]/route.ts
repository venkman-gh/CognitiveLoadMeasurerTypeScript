import { NextRequest, NextResponse } from 'next/server';
import { shapeImageRepository } from '@/lib/database/repositories';

export async function DELETE(
    request: NextRequest,
    { params }: { params: Promise<{ id: string }> }
) {
    try {
        let { id } = await params;

        if (!id) {
            return NextResponse.json(
                { error: 'Shape ID is required' },
                { status: 400 }
            );
        }

        id = id.toUpperCase();
        const success = await shapeImageRepository.delete(id);

        if (success) {
            return NextResponse.json({ success: true });
        } else {
            const availableShapes = await shapeImageRepository.getAll();
            return NextResponse.json(
                {
                    error: `Shape with ID ${id} not found`,
                    availableShapes
                },
                { status: 404 }
            );
        }
    } catch (unknownError: unknown) {
        if (
            typeof unknownError === 'object' &&
            unknownError !== null &&
            'code' in unknownError &&
            (unknownError as { code: unknown }).code === 'SQLITE_CONSTRAINT_TRIGGER'
        ) {
            return NextResponse.json(
                { error: 'Shape cannot be deleted as it is used in a task.' },
                { status: 400 }
            );
        }

        console.error('Error deleting shape image:', unknownError);
        return NextResponse.json(
            { error: 'Internal server error' },
            { status: 500 }
        );
    }
}

export async function PATCH(
    request: NextRequest,
    { params }: { params: Promise<{ id: string }> }
) {
    try {
        const { id } = await params;

        if (!id) {
            return NextResponse.json(
                { error: 'Shape ID is required' },
                { status: 400 }
            );
        }

        const body = await request.json();
        const { fileName, data } = body;

        // Require at least one field to update
        if (!fileName && !data) {
            return NextResponse.json(
                { error: 'At least one of "fileName" or "data" must be provided' },
                { status: 400 }
            );
        }

        const updateFields: Record<string, string> = {};

        if (fileName !== undefined) {
            const trimmedName = fileName.trim();

            if (trimmedName.length === 0) {
                return NextResponse.json(
                    { error: 'Filename cannot be empty' },
                    { status: 400 }
                );
            }

            if (trimmedName.length > 255) {
                return NextResponse.json(
                    { error: 'Filename must be 255 characters or less' },
                    { status: 400 }
                );
            }

            updateFields.fileName = trimmedName;
        }

        if (data !== undefined) {
            const trimmedData = data.trim();

            if (!trimmedData.startsWith('<svg') || !trimmedData.endsWith('</svg>')) {
                return NextResponse.json(
                    { error: 'Invalid SVG content' },
                    { status: 400 }
                );
            }

            updateFields.data = btoa(trimmedData);
        }

        console.warn('Updating shape with ID:', id.toUpperCase(), 'with fields:', updateFields);
        const updatedShape = await shapeImageRepository.update(id.toUpperCase(), updateFields);

        if (!updatedShape) {
            return NextResponse.json(
                { error: `Shape with ID ${id} not found` },
                { status: 404 }
            );
        }

        return NextResponse.json(updatedShape, { status: 200 });
    } catch (error) {
        console.error('Error updating shape:', error);
        return NextResponse.json(
            { error: 'Internal server error' },
            { status: 500 }
        );
    }
}

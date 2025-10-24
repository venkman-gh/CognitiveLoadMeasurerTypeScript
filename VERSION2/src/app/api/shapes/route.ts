import { NextRequest, NextResponse } from 'next/server';
import { shapeImageRepository } from '@/lib/database/repositories';

export async function GET() {
    try {
        const shapes = await shapeImageRepository.getAll();
        return NextResponse.json(shapes);
    } catch (error) {
        console.error('Error fetching shapes:', error);
        return NextResponse.json(
            { error: 'Internal server error' },
            { status: 500 }
        );
    }
}

export async function POST(request: NextRequest) {
    try {
        const body = await request.json();
        const { fileName, data } = body;

        // Validate required fields
        if (!fileName || !data) {
            return NextResponse.json(
                { error: 'Filename and SVG data are required' },
                { status: 400 }
            );
        }

        // Trim and basic sanity checks
        const trimmedName = fileName.trim();
        const trimmedData = data.trim();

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

        if (!trimmedData.startsWith('<svg') || !trimmedData.endsWith('</svg>')) {
            return NextResponse.json(
                { error: 'Invalid SVG content' },
                { status: 400 }
            );
        }

        // Compute metadata
        const fileExtension = '.svg';

        // Create the shape record
        const newShape = await shapeImageRepository.create({
            fileName: trimmedName,
            fileExtension,
            data: btoa(trimmedData),
        });

        return NextResponse.json(newShape, { status: 201 });
    } catch (error) {
        console.error('Error creating shape:', error);
        return NextResponse.json(
            { error: 'Internal server error' },
            { status: 500 }
        );
    }
}

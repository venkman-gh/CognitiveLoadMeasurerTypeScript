import { NextRequest, NextResponse } from 'next/server';
import { researcherRepository } from '@/lib/database/repositories';

export async function DELETE(
    request: NextRequest,
    { params }: { params: Promise<{ id: string }> }
) {
    try {
        const { id } = await params;

        if (!id) {
            return NextResponse.json(
                { error: 'Researcher ID is required' },
                { status: 400 }
            );
        }

        const success = await researcherRepository.delete(id);

        if (success) {
            return NextResponse.json({ success: true });
        } else {
            return NextResponse.json(
                { error: 'Failed to delete researcher' },
                { status: 404 }
            );
        }
    } catch (error) {
        console.error('Error deleting researcher:', error);
        return NextResponse.json(
            { error: 'Internal server error' },
            { status: 500 }
        );
    }
}
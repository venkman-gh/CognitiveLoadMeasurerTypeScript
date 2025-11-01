import { NextRequest, NextResponse } from 'next/server';
import { participantRepository } from '@/lib/database/repositories/participants';

interface PageProps {
    params: Promise<{ id: string }>;
}

/**
 * POST /api/experiments/[id]/start
 * Start an experiment session with a participant name
 */
export async function POST(request: NextRequest, { params }: PageProps) {
    try {
        const { id: experimentId } = await params;
        const body = await request.json();
        const { participantName } = body;

        if (!participantName || typeof participantName !== 'string') {
            return NextResponse.json(
                { error: 'Participant name is required' },
                { status: 400 }
            );
        }

        const trimmedName = participantName.trim();
        if (trimmedName.length === 0) {
            return NextResponse.json(
                { error: 'Participant name cannot be empty' },
                { status: 400 }
            );
        }

        // Check if name is unique within this experiment
        const isUnique = await participantRepository.isNameUniqueInExperiment(
            trimmedName,
            experimentId
        );

        if (!isUnique) {
            return NextResponse.json(
                { error: 'Participant name already exists for this experiment' },
                { status: 409 }
            );
        }

        // Create participant and link to experiment
        const { participantId, participantExperimentId } =
            await participantRepository.createWithExperiment(trimmedName, experimentId);

        return NextResponse.json(
            {
                participantId,
                participantExperimentId,
            },
            { status: 201 }
        );
    } catch (error) {
        console.error('Error starting experiment session:', error);
        return NextResponse.json(
            { error: 'Failed to start experiment session' },
            { status: 500 }
        );
    }
}

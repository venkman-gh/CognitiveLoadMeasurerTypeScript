import { NextRequest, NextResponse } from 'next/server';
import { participantRepository } from '@/lib/database/repositories/participants';

interface PageProps {
    params: Promise<{ id: string }>;
}

/**
 * GET /api/participants/experiments/[id]/completed-tasks
 * Get list of completed task IDs for a participant experiment session
 */
export async function GET(request: NextRequest, { params }: PageProps) {
    try {
        const { id: participantExperimentId } = await params;

        const completedTaskIds = await participantRepository.getCompletedTaskIds(
            participantExperimentId
        );

        return NextResponse.json(
            {
                completedTaskIds,
            },
            { status: 200 }
        );
    } catch (error) {
        console.error('Error fetching completed tasks:', error);
        return NextResponse.json(
            { error: 'Failed to fetch completed tasks' },
            { status: 500 }
        );
    }
}

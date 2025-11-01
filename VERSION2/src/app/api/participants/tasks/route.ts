import { NextRequest, NextResponse } from 'next/server';
import { participantRepository } from '@/lib/database/repositories/participants';

/**
 * Format milliseconds to HH:MM:SS.mmmmmmm
 */
function formatDuration(milliseconds: number): string {
    const hours = Math.floor(milliseconds / 3600000);
    const minutes = Math.floor((milliseconds % 3600000) / 60000);
    const seconds = Math.floor((milliseconds % 60000) / 1000);
    const ms = milliseconds % 1000;

    // Pad the fractional seconds to 7 digits (microseconds precision)
    const fractionalSeconds = (ms / 1000).toFixed(7).substring(2);

    return `${String(hours).padStart(2, '0')}:${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}.${fractionalSeconds}`;
}

/**
 * Format Date to YYYY-MM-DD HH:MM:SS.mmmmmm
 */
function formatDateTime(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    const hours = String(date.getHours()).padStart(2, '0');
    const minutes = String(date.getMinutes()).padStart(2, '0');
    const seconds = String(date.getSeconds()).padStart(2, '0');
    const ms = date.getMilliseconds();

    // Pad to 6 digits for microseconds (we only have milliseconds, so pad with zeros)
    const fractionalSeconds = String(ms).padStart(3, '0') + '000';

    return `${year}-${month}-${day} ${hours}:${minutes}:${seconds}.${fractionalSeconds}`;
}

/**
 * POST /api/participants/tasks
 * Record a completed task for a participant
 */
export async function POST(request: NextRequest) {
    try {
        const body = await request.json();
        const {
            participantExperimentId,
            taskConfigurationId,
            windowWidth,
            windowHeight,
            duration,
            nrOfClicks,
        } = body;

        // Validate required fields
        if (!participantExperimentId || !taskConfigurationId) {
            return NextResponse.json(
                { error: 'Missing required fields' },
                { status: 400 }
            );
        }

        if (typeof nrOfClicks !== 'number' || nrOfClicks < 0) {
            return NextResponse.json(
                { error: 'Invalid number of clicks' },
                { status: 400 }
            );
        }

        if (typeof windowWidth !== 'number' || typeof windowHeight !== 'number') {
            return NextResponse.json(
                { error: 'Invalid window dimensions' },
                { status: 400 }
            );
        }

        if (typeof duration !== 'number' || duration < 0) {
            return NextResponse.json(
                { error: 'Invalid duration' },
                { status: 400 }
            );
        }

        // Format duration and datetime
        const formattedDuration = formatDuration(duration);
        const formattedDateTime = formatDateTime(new Date());

        // Record the task completion
        const taskId = await participantRepository.recordTaskCompletion({
            participantExperimentId,
            taskConfigurationId,
            windowWidth,
            windowHeight,
            duration: formattedDuration,
            dateTime: formattedDateTime,
            nrOfClicks,
        });

        return NextResponse.json(
            {
                taskId,
                success: true,
            },
            { status: 201 }
        );
    } catch (error) {
        console.error('Error recording task completion:', error);
        return NextResponse.json(
            { error: 'Failed to record task completion' },
            { status: 500 }
        );
    }
}

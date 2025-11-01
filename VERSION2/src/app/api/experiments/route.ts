import { NextRequest, NextResponse } from 'next/server';
import { experimentRepository, researcherRepository } from '@/lib/database/repositories';
import type { Task } from "@/lib/database/models";

export async function GET() {
    try {
        const experiments = await experimentRepository.getAll();
        return NextResponse.json(experiments, { status: 200 });
    } catch (error) {
        console.error('Error fetching experiments:', error);
        return NextResponse.json(
            { error: 'Internal server error' },
            { status: 500 }
        );
    }
}

export async function POST(request: NextRequest) {
    try {
        const body = await request.json();
        const {
            title,
            description,
            debriefingDescription,
            createdBy,
            randomizeTasks,
            isCompleted,
            tasks
        } = body;

        // Validate required fields
        if (!title || !createdBy) {
            return NextResponse.json(
                { error: 'Title and researcher are required' },
                { status: 400 }
            );
        }

        // Trim and basic sanity checks
        const trimmedTitle = title.trim();

        if (trimmedTitle.length === 0) {
            return NextResponse.json(
                { error: 'Title cannot be empty' },
                { status: 400 }
            );
        }

        if (trimmedTitle.length > 255) {
            return NextResponse.json(
                { error: 'Title must be 255 characters or less' },
                { status: 400 }
            );
        }

        // Check if researcher exists
        const researcher = await researcherRepository.getById(createdBy);
        if (!researcher) {
            return NextResponse.json(
                { error: 'Researcher not found' },
                { status: 404 }
            );
        }

        // Ensure tasks is an array of Task
        const taskObjects: Task[] = Array.isArray(tasks) ? tasks : [];

        // Determine the maximum gridComplexityBaselineSize among the tasks
        let gridBaselineSize = 0;
        for (const task of taskObjects) {
            const taskGridSize = task.rows * task.columns;

            if (taskGridSize > gridBaselineSize){
                gridBaselineSize = taskGridSize;
            }
        }

        // Create the experiment record
        const experimentId = await experimentRepository.create({
            title: trimmedTitle,
            description: description?.trim() || null,
            debriefingDescription: debriefingDescription?.trim() || null,
            createdBy,
            randomizeTasks: randomizeTasks ? 1 : 0,
            isCompleted: isCompleted ? 1 : 0,
            gridComplexityBaselineSize: gridBaselineSize
        });

        // Fetch the created experiment with researcher details
        const newExperiment = await experimentRepository.getById(experimentId);

        if (!newExperiment) {
            throw new Error('Failed to fetch created experiment');
        }

        // Add researcher details to match ExperimentWithResearcher type
        const experimentWithResearcher = {
            ...newExperiment,
            researcher: {
                id: researcher.id,
                firstName: researcher.firstName,
                lastName: researcher.lastName,
                email: `${researcher.firstName}@example.com`,
                institution: 'Not specified',
            },
        };

        // Add tasks to the experiment if taskIds are provided
        for (const task of taskObjects) {
            await experimentRepository.addTaskToExperiment(experimentId, task.id);
        }

        return NextResponse.json(experimentWithResearcher, { status: 201 });
    } catch (error) {
        console.error('Error creating experiment:', error);
        return NextResponse.json(
            { error: 'Internal server error' },
            { status: 500 }
        );
    }
}

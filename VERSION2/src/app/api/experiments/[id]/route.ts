import { NextRequest, NextResponse } from 'next/server';
import { experimentRepository, researcherRepository } from '@/lib/database/repositories';
import { Task } from "@/lib/database/models";

export async function GET(
    request: NextRequest,
    { params }: { params: Promise<{ id: string }> }
) {
    try {
        const { id } = await params;
        const experiment = await experimentRepository.getById(id);

        if (!experiment) {
            return NextResponse.json(
                { error: 'Experiment not found' },
                { status: 404 }
            );
        }

        return NextResponse.json(experiment, { status: 200 });
    } catch (error) {
        console.error('Error fetching experiment:', error);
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
        const body = await request.json();
        const {
            title,
            description,
            debriefingDescription,
            createdBy,
            randomizeTasks,
            isCompleted,
            tasks,
        } = body;

        // Check if experiment exists
        const existingExperiment = await experimentRepository.getById(id);
        if (!existingExperiment) {
            return NextResponse.json(
                { error: 'Experiment not found' },
                { status: 404 }
            );
        }

        // Validate title if provided
        if (title !== undefined) {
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
        }

        // Check if researcher exists if provided
        if (createdBy !== undefined) {
            const researcher = await researcherRepository.getById(createdBy);
            if (!researcher) {
                return NextResponse.json(
                    { error: 'Researcher not found' },
                    { status: 404 }
                );
            }
        }

        // Ensure tasks is an array of Task
        const taskObjects: Task[] = Array.isArray(tasks) ? tasks : [];

        // Determine the maximum gridComplexityBaselineSize among the current tasks
        let gridBaselineSize = 0;
        for (const task of taskObjects) {
            const taskGridSize = task.rows * task.columns;

            if (taskGridSize > gridBaselineSize){
                gridBaselineSize = taskGridSize;
            }
        }

        // Update the experiment
        const updateData: Partial<{
            title: string;
            description: string | null;
            debriefingDescription: string | null;
            createdBy: string;
            randomizeTasks: number;
            isCompleted: number;
            gridComplexityBaselineSize: number;
        }> = {};

        if (title !== undefined) updateData.title = title.trim();
        if (description !== undefined) updateData.description = description.trim() || null;
        if (debriefingDescription !== undefined)
            updateData.debriefingDescription = debriefingDescription.trim() || null;
        if (createdBy !== undefined) updateData.createdBy = createdBy;
        if (randomizeTasks !== undefined) updateData.randomizeTasks = randomizeTasks ? 1 : 0;
        if (isCompleted !== undefined) updateData.isCompleted = isCompleted ? 1 : 0;
        if (gridBaselineSize !== undefined)
            updateData.gridComplexityBaselineSize = gridBaselineSize;

        await experimentRepository.update(id, updateData);

        // Fetch the updated experiment with counts
        const updatedExperiment = await experimentRepository.getById(id);

        if (!updatedExperiment) {
            throw new Error('Failed to fetch updated experiment');
        }

        // Fetch researcher details
        const researcher = await researcherRepository.getById(updatedExperiment.createdBy);

        if (!researcher) {
            throw new Error('Researcher not found');
        }

        // Add researcher details to match ExperimentWithResearcher type
        const experimentWithResearcher = {
            ...updatedExperiment,
            researcher: {
                id: researcher.id,
                firstName: researcher.firstName,
                lastName: researcher.lastName,
                email: `${researcher.firstName}@example.com`,
                institution: 'Not specified',
            },
        };
        
        const assigned = await experimentRepository.getExperimentTasks(id);
        const taskIds = assigned.map(a => a.taskId)
        for (const taskId of taskIds) {
            await experimentRepository.removeTaskFromExperiment(id, taskId);
        }

        // Add tasks to the experiment if taskIds are provided
        for (const task of taskObjects) {
            await experimentRepository.addTaskToExperiment(id, task.id);
        }

        return NextResponse.json(experimentWithResearcher, { status: 200 });
    } catch (error) {
        console.error('Error updating experiment:', error);
        return NextResponse.json(
            { error: 'Internal server error' },
            { status: 500 }
        );
    }
}

export async function DELETE(
    request: NextRequest,
    { params }: { params: Promise<{ id: string }> }
) {
    try {
        const { id } = await params;

        // Check if experiment exists
        const existingExperiment = await experimentRepository.getById(id);
        if (!existingExperiment) {
            return NextResponse.json(
                { error: 'Experiment not found' },
                { status: 404 }
            );
        }

        // Delete the experiment
        await experimentRepository.delete(id);

        return NextResponse.json(
            { message: 'Experiment deleted successfully' },
            { status: 200 }
        );
    } catch (error) {
        console.error('Error deleting experiment:', error);
        return NextResponse.json(
            { error: 'Internal server error' },
            { status: 500 }
        );
    }
}

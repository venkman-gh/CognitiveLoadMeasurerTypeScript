/**
 * Example usage of the repository pattern with comprehensive database operations
 * This file demonstrates how to use all the repositories and models
 */

/* eslint-disable @typescript-eslint/no-explicit-any */
/* eslint-disable @typescript-eslint/no-unused-vars */

import {
    experimentRepository,
    researcherRepository,
    participantRepository,
    taskRepository,
    shapeImageRepository,
    participantTaskRepository
} from '../repositories';

import type {
    Experiment,
    Researcher,
    Participant,
    Task,
    ShapeImage,
    ParticipantTask
} from '../models';

/**
 * Example 1: Creating a complete research workflow
 */
export async function createResearchWorkflow() {
    try {
        // 1. Create a researcher
        const researcherId = await researcherRepository.create({
            firstName: 'Dr. Jane',
            lastName: 'Smith'
        });

        // 2. Create participants
        const participant1Id = await participantRepository.create({
            name: 'John Doe'
        });

        const participant2Id = await participantRepository.create({
            name: 'Jane Doe'
        });

        // 3. Create shape images
        const shapeImage = await shapeImageRepository.create({
            fileName: 'circle.png',
            fileExtension: 'png',
            data: 'base64encodeddata' // SVG data as base64 string
        });

        // 4. Create tasks
        const taskId = await taskRepository.create({
            nr: 'T001',
            description: 'Identify the odd shape',
            hexBackgroundColor: '#FFFFFF',
            rows: 4,
            columns: 4,
            solutionRow: 2,
            solutionColumn: 3,
            gridComplexityBaselineSize: 16,
            munznerRankingCsv: '1,2,3,4',
            solutionShapeImageId: shapeImage.id,
            enableAnimation: 1,
            complexityScore: 7.5
        });

        // 5. Create an experiment
        const experimentId = await experimentRepository.create({
            title: 'Visual Perception Study',
            description: 'Study on visual perception and cognitive load',
            debriefingDescription: 'Thank you for participating',
            createdBy: researcherId,
            isCompleted: 0,
            randomizeTasks: 1,
            gridComplexityBaselineSize: 16
        });

        // 6. Add task to experiment
        await experimentRepository.addTaskToExperiment(experimentId, taskId);

        // 7. Add participants to experiment
        await participantRepository.addToExperiment(participant1Id, experimentId);
        await participantRepository.addToExperiment(participant2Id, experimentId);

        console.log('Research workflow created successfully!');
        return {
            researcherId,
            experimentId,
            taskId,
            participantIds: [participant1Id, participant2Id]
        };

    } catch (error) {
        console.error('Error creating research workflow:', error);
        throw error;
    }
}

/**
 * Example 2: Fetching comprehensive experiment data
 */
export async function getExperimentAnalytics(experimentId: string) {
    try {
        // Get experiment with all details
        const experiment = await experimentRepository.getAllWithResearcher();
        const experimentDetails = experiment.find((exp: any) => exp.id === experimentId);

        if (!experimentDetails) {
            throw new Error('Experiment not found');
        }

        // Get participants for this experiment
        const participants = await participantRepository.getExperimentParticipants(experimentId);

        // Get tasks for this experiment
        const tasks = await experimentRepository.getExperimentTasks(experimentId);

        // Get participant task results
        const participantTasks = await participantTaskRepository.getByExperiment(experimentId);

        // Get researcher details
        const researcher = await researcherRepository.getByIdWithCounts(experimentDetails.createdBy);

        return {
            experiment: experimentDetails,
            researcher,
            participants,
            tasks,
            participantTasks,
            stats: {
                totalParticipants: participants.length,
                totalTasks: tasks.length,
                completedTasks: participantTasks.length,
                averageTaskTime: participantTasks.reduce((acc: number, task: any) =>
                    acc + parseFloat(task.duration || '0'), 0) / participantTasks.length
            }
        };

    } catch (error) {
        console.error('Error fetching experiment analytics:', error);
        throw error;
    }
}

/**
 * Example 3: Participant performance analysis
 */
export async function getParticipantPerformance(participantId: string) {
    try {
        // Get participant with experiment details
        const participant = await participantRepository.getByIdWithExperiments(participantId);

        if (!participant) {
            throw new Error('Participant not found');
        }

        // Get all tasks completed by this participant
        const participantTasks = await participantTaskRepository.getByParticipant(participantId);

        // Get detailed task information
        const taskDetails = await Promise.all(
            participantTasks.map(async (pt: any) => {
                const task = await taskRepository.getById(pt.taskConfigurationId);
                return {
                    participantTask: pt,
                    task
                };
            })
        );

        return {
            participant,
            taskPerformance: taskDetails,
            stats: {
                totalTasksCompleted: participantTasks.length,
                averageClicks: participantTasks.reduce((acc: number, task: any) =>
                    acc + task.nrOfClicks, 0) / participantTasks.length,
                averageDuration: participantTasks.reduce((acc: number, task: any) =>
                    acc + parseFloat(task.duration || '0'), 0) / participantTasks.length
            }
        };

    } catch (error) {
        console.error('Error fetching participant performance:', error);
        throw error;
    }
}

/**
 * Example 4: Task difficulty analysis
 */
export async function getTaskDifficultyAnalysis() {
    try {
        // Get all tasks with details
        const tasks = await taskRepository.getAllWithCounts();

        // Get task summaries for performance metrics
        const taskSummaries = await taskRepository.getSummaries();

        // Analyze task difficulty based on complexity score and usage
        const difficultyAnalysis = tasks.map((task: any) => {
            const summary = taskSummaries.find((s: any) => s.id === task.id);

            return {
                task,
                difficulty: {
                    complexityScore: task.complexityScore,
                    usageFrequency: task.experimentCount,
                    difficultyRating: task.complexityScore > 8 ? 'Hard' :
                        task.complexityScore > 5 ? 'Medium' : 'Easy'
                }
            };
        });

        // Sort by complexity score
        difficultyAnalysis.sort((a: any, b: any) => b.task.complexityScore - a.task.complexityScore);

        return {
            totalTasks: tasks.length,
            difficultyDistribution: {
                easy: difficultyAnalysis.filter((t: any) => t.difficulty.difficultyRating === 'Easy').length,
                medium: difficultyAnalysis.filter((t: any) => t.difficulty.difficultyRating === 'Medium').length,
                hard: difficultyAnalysis.filter((t: any) => t.difficulty.difficultyRating === 'Hard').length
            },
            taskAnalysis: difficultyAnalysis
        };

    } catch (error) {
        console.error('Error analyzing task difficulty:', error);
        throw error;
    }
}

/**
 * Example 5: Researcher dashboard data
 */
export async function getResearcherDashboard(researcherId: string) {
    try {
        // Get researcher with counts
        const researcher = await researcherRepository.getByIdWithCounts(researcherId);

        if (!researcher) {
            throw new Error('Researcher not found');
        }

        // Get all experiments for this researcher
        const experiments = await researcherRepository.getExperiments(researcherId);

        // Get experiment details with counts
        const experimentDetails = await Promise.all(
            experiments.map((exp: any) => experimentRepository.getByIdWithCounts(exp.id))
        );

        // Calculate statistics
        const stats = {
            totalExperiments: experiments.length,
            completedExperiments: experiments.filter((exp: any) => exp.isCompleted === 1).length,
            activeExperiments: experiments.filter((exp: any) => exp.isCompleted === 0).length,
            totalParticipants: experimentDetails.reduce((acc, exp) =>
                acc + (exp?.participantCount || 0), 0),
            totalTasks: experimentDetails.reduce((acc, exp) =>
                acc + (exp?.taskCount || 0), 0)
        };

        return {
            researcher,
            experiments: experimentDetails.filter(Boolean),
            stats
        };

    } catch (error) {
        console.error('Error fetching researcher dashboard:', error);
        throw error;
    }
}

/**
 * Example 6: Clean up unused resources
 */
export async function cleanupUnusedResources() {
    try {
        // Find unused shape images
        const unusedImages = await shapeImageRepository.getUnusedImages();

        console.log(`Found ${unusedImages.length} unused shape images`);

        // Optionally delete them (commented out for safety)
        // for (const image of unusedImages) {
        //     await shapeImageRepository.delete(image.id);
        // }

        // Get tasks without experiments
        const allTasks = await taskRepository.getAllWithCounts();
        const unusedTasks = allTasks.filter(task => task.experimentCount === 0);

        console.log(`Found ${unusedTasks.length} unused tasks`);

        return {
            unusedImages: unusedImages.length,
            unusedTasks: unusedTasks.length,
            report: {
                unusedImages,
                unusedTasks
            }
        };

    } catch (error) {
        console.error('Error during cleanup:', error);
        throw error;
    }
}
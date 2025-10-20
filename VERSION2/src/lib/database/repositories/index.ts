// Central export file for all repositories
export { default as ExperimentRepository, experimentRepository } from './experiments';
export { ResearcherRepository } from './researchers';
export { default as ParticipantRepository, participantRepository } from './participants';
export { default as TaskRepository, taskRepository } from './tasks';
export { ShapeImageRepository } from './shapeImages';
export { default as ParticipantTaskRepository, participantTaskRepository } from './participantTasks';

// Export instances for convenience
export { researcherRepository } from './researchers';
export { shapeImageRepository } from './shapeImages';
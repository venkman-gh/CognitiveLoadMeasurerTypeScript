import { relations } from "drizzle-orm/relations";
import { researchers, experiments, shapeImages, tasks, participants, participantExperiments, experimentTasks, taskConfigurationShapeImages, participantTasks, participantTaskRecordedDatasets } from "./schema";

export const experimentsRelations = relations(experiments, ({one, many}) => ({
	researcher: one(researchers, {
		fields: [experiments.createdBy],
		references: [researchers.id]
	}),
	participantExperiments: many(participantExperiments),
	experimentTasks: many(experimentTasks),
}));

export const researchersRelations = relations(researchers, ({many}) => ({
	experiments: many(experiments),
}));

export const tasksRelations = relations(tasks, ({one, many}) => ({
	shapeImage: one(shapeImages, {
		fields: [tasks.solutionShapeImageId],
		references: [shapeImages.id]
	}),
	experimentTasks: many(experimentTasks),
	taskConfigurationShapeImages: many(taskConfigurationShapeImages),
	participantTasks: many(participantTasks),
}));

export const shapeImagesRelations = relations(shapeImages, ({many}) => ({
	tasks: many(tasks),
	taskConfigurationShapeImages: many(taskConfigurationShapeImages),
}));

export const participantExperimentsRelations = relations(participantExperiments, ({one, many}) => ({
	participant: one(participants, {
		fields: [participantExperiments.participantId],
		references: [participants.id]
	}),
	experiment: one(experiments, {
		fields: [participantExperiments.experimentId],
		references: [experiments.id]
	}),
	participantTasks: many(participantTasks),
}));

export const participantsRelations = relations(participants, ({many}) => ({
	participantExperiments: many(participantExperiments),
}));

export const experimentTasksRelations = relations(experimentTasks, ({one}) => ({
	task: one(tasks, {
		fields: [experimentTasks.taskConfigurationId],
		references: [tasks.id]
	}),
	experiment: one(experiments, {
		fields: [experimentTasks.experimentId],
		references: [experiments.id]
	}),
}));

export const taskConfigurationShapeImagesRelations = relations(taskConfigurationShapeImages, ({one}) => ({
	task: one(tasks, {
		fields: [taskConfigurationShapeImages.taskConfigurationId],
		references: [tasks.id]
	}),
	shapeImage: one(shapeImages, {
		fields: [taskConfigurationShapeImages.shapeImageId],
		references: [shapeImages.id]
	}),
}));

export const participantTasksRelations = relations(participantTasks, ({one, many}) => ({
	task: one(tasks, {
		fields: [participantTasks.taskConfigurationId],
		references: [tasks.id]
	}),
	participantExperiment: one(participantExperiments, {
		fields: [participantTasks.participantExperimentId],
		references: [participantExperiments.id]
	}),
	participantTaskRecordedDatasets: many(participantTaskRecordedDatasets),
}));

export const participantTaskRecordedDatasetsRelations = relations(participantTaskRecordedDatasets, ({one}) => ({
	participantTask: one(participantTasks, {
		fields: [participantTaskRecordedDatasets.participantTaskId],
		references: [participantTasks.id]
	}),
}));
import { Experiment } from "./experiment";
import { Participant } from "./participant";
import { Task } from "./task";

export interface ParticipantTask {
    id: string;
    windowWidth: number;
    windowHeight: number;
    dateTime: string;
    duration: string;
    nrOfClicks: number;
    participantId: string;
    participant: Participant;
    participantExperimentId: string;
    taskConfigurationId: string;
    task: Task;
    experiment: Experiment;
    participantTaskRecordedDataId: string;
    createdAt: string;
    updateAt: string;
}
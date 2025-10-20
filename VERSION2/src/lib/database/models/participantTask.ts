export interface ParticipantTask {
    id: string;
    windowWidth: number;
    windowHeight: number;
    dateTime: string;
    duration: string;
    nrOfClicks: number;
    participantId: string;
    participantExperimentId: string;
    taskConfigurationId: string;
    participantTaskRecordedDataId: string;
    createdAt: string;
    updateAt: string;
}

export interface ParticipantTaskWithDetails extends ParticipantTask {
    participant: {
        id: string;
        name: string;
    };
    task: {
        id: string;
        nr: string;
        description: string;
        complexityScore: number;
    };
    experiment: {
        id: string;
        title: string;
    };
}

export interface ParticipantTaskSummary {
    id: string;
    participantName: string;
    taskNumber: string;
    experimentTitle: string;
    duration: string;
    nrOfClicks: number;
    completedAt: string;
    performance: number;
}
export interface Participant {
    id: string;
    name: string;
    createdAt: string;
    updateAt: string;
}

export interface ParticipantWithCounts extends Participant {
    experimentCount: number;
    taskCount: number;
}

export interface ParticipantWithExperiments extends ParticipantWithCounts {
    experiments: {
        id: string;
        title: string;
        isCompleted: number;
        participatedAt: string;
    }[];
}

export interface ParticipantExperiment {
    id: string;
    participantId: string;
    experimentId: string;
    createdAt: string;
    updateAt: string;
}
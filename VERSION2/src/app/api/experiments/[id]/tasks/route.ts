import { NextResponse } from "next/server";
import { experimentRepository } from "@/lib/database/repositories/experiments";

export async function GET(
    request: Request,
    { params }: { params: Promise<{ id: string }> }
) {
    const { id: experimentId } = await params;

    try {
        // returns { taskId: string }[]
        const assigned = await experimentRepository.getExperimentTasks(experimentId);
        const ids = assigned.map(a => a.taskId);

        return NextResponse.json(ids, { status: 200 });
    } catch (err) {
        console.error('Failed to load experiment tasks: ', err);
        return NextResponse.json({ error: 'Failed to load experiment tasks' }, { status: 500 });
    }
}
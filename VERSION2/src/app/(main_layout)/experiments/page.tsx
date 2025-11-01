import {
    experimentRepository,
    researcherRepository,
    taskRepository,
} from '@/lib/database/repositories';
import ExperimentsClient from './components/ExperimentsClient';

export default async function ExperimentsPage() {
    const experiments = await experimentRepository.getAll();
    const researchers = await researcherRepository.getAll();
    const tasks = await taskRepository.getAll();

    return (
        <div className='space-y-8'>
            {/* Client component for interactive content */}
            <ExperimentsClient
                initialExperiments={experiments}
                researchers={researchers}
                tasks={tasks}
            />
        </div>
    );
}

import {
	experimentRepository,
	researcherRepository,
} from '@/lib/database/repositories';
import ExperimentsClient from './components/ExperimentsClient';

export default async function ExperimentsPage() {
	const experiments = await experimentRepository.getAllWithResearcher();
	const researchers = await researcherRepository.getAll();

	return (
		<div className='space-y-8'>
			{/* Client component for interactive content */}
			<ExperimentsClient
				initialExperiments={experiments}
				researchers={researchers}
			/>
		</div>
	);
}

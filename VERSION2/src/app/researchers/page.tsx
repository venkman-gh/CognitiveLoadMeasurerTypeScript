import { researcherRepository } from '@/lib/database/repositories';
import ResearchersClient from './components/ResearchersClient';

export default async function ResearchersPage() {
	const researchers = await researcherRepository.getAllWithCounts();

	return <ResearchersClient initialResearchers={researchers} />;
}

import Link from 'next/link';
import {
	Card,
	CardContent,
	CardDescription,
	CardHeader,
	CardTitle,
} from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import {
	experimentRepository,
	type ExperimentWithCounts,
} from '@/lib/database/repositories/experiments';
import { Users, Shapes, FlaskConical, CheckSquare, Plus } from 'lucide-react';

const itemCards = [
	{
		key: 'researchers',
		name: 'Researchers',
		href: '/researchers',
		icon: Users,
		color: 'bg-blue-100',
	},
	{
		key: 'experiments',
		name: 'Experiments',
		href: '/experiments',
		icon: FlaskConical,
		color: 'bg-red-100',
	},
	{
		key: 'tasks',
		name: 'Tasks',
		href: '/tasks',
		icon: CheckSquare,
		color: 'bg-yellow-100',
	},
	{
		key: 'shapes',
		name: 'Shapes',
		href: '/shapes',
		icon: Shapes,
		color: 'bg-green-100',
	},
];

export default async function Home() {
	const experiments: ExperimentWithCounts[] =
		await experimentRepository.getAllWithCounts();
	return (
		<div className='space-y-8'>
			{/* Header */}
			<div>
				<h1 className='text-3xl font-bold'>Home</h1>
				<p className='text-muted-foreground'>
					Welcome to the Cognitive Load Measurer. Manage your research
					experiments, tasks, and participants.
				</p>
			</div>

			{/* Item Cards */}
			<div className='grid gap-6 md:grid-cols-2 lg:grid-cols-4'>
				{itemCards.map(item => {
					const Icon = item.icon;

					return (
						<Link key={item.key} href={item.href} className='block'>
							<Card
								key={item.key}
								className={`${item.color} transition hover:scale-[1.025]`}>
								<CardHeader className='flex justify-end'>
									<Icon className='h-10 w-10 text-muted-foreground' />
								</CardHeader>
								<CardContent>
									<CardTitle className='text-2xl'>{item.name}</CardTitle>
								</CardContent>
							</Card>
						</Link>
					);
				})}
			</div>

			{/* Quick Actions */}
			<div className='grid gap-6 md:grid-cols-2'>
				<Card>
					<CardHeader>
						<CardTitle>Quick Actions</CardTitle>
						<CardDescription>Common tasks to get you started</CardDescription>
					</CardHeader>

					<CardContent className='space-y-4'>
						<div className='grid gap-2'>
							<Link href='/researchers/add'>
								<Button variant='outline' className='w-full justify-start'>
									<Plus className='mr-2 h-4 w-4' />
									Create new Researcher
								</Button>
							</Link>

							<Link href='/experiments/add'>
								<Button variant='outline' className='w-full justify-start'>
									<Plus className='mr-2 h-4 w-4' />
									Create new Experiment
								</Button>
							</Link>

							<Link href='/tasks/add'>
								<Button variant='outline' className='w-full justify-start'>
									<Plus className='mr-2 h-4 w-4' />
									Create new Task
								</Button>
							</Link>

							<Link href='/shapes/add'>
								<Button variant='outline' className='w-full justify-start'>
									<Plus className='mr-2 h-4 w-4' />
									Create new Shape
								</Button>
							</Link>
						</div>
					</CardContent>
				</Card>

				{/* Recent Experiments */}
				<Card>
					<CardHeader>
						<CardTitle>Recent Experiments</CardTitle>
						<CardDescription>Your latest experiments</CardDescription>
					</CardHeader>

					<CardContent>
						<div className='space-y-4'>
							{experiments.slice(0, 3).map(experiment => (
								<div
									key={experiment.id}
									className='flex items-center justify-between p-3 border rounded-lg'>
									<div>
										<h1 className='font-medium'>{experiment.title}</h1>
										<p className='text-sm text-muted-foreground'>
											{experiment.taskCount} tasks •{' '}
											{experiment.participantCount} participants
										</p>
									</div>
									<Badge
										variant={experiment.isCompleted ? 'secondary' : 'default'}>
										{experiment.isCompleted ? 'Completed' : 'Active'}
									</Badge>
								</div>
							))}

							<Link href='/experiments'>
								<Button variant='ghost' className='w-full'>
									View All Experiments
								</Button>
							</Link>
						</div>
					</CardContent>
				</Card>
			</div>
		</div>
	);
}

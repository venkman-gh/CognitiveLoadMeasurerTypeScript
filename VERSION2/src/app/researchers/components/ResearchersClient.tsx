'use client';

import { useState } from 'react';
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
	Table,
	TableBody,
	TableCell,
	TableHead,
	TableHeader,
	TableRow,
} from '@/components/ui/table';
import {
	Tooltip,
	TooltipContent,
	TooltipTrigger,
} from '@/components/ui/tooltip';
import type { ResearcherWithCounts } from '@/lib/database/models';
import { formatDate } from '@/lib/utils';
import { Plus, Edit, Trash2 } from 'lucide-react';

interface ResearchersClientProps {
	initialResearchers: ResearcherWithCounts[];
}

function onAddResearcherClick() {
	// Implement add researcher functionality here
	console.log('Add Researcher button clicked');
}

async function onEditClick(researcherId: string) {
	// Implement edit functionality here
	console.log('Edit researcher with ID:', researcherId);
}

export default function ResearchersClient({
	initialResearchers,
}: ResearchersClientProps) {
	const [researchers, setResearchers] =
		useState<ResearcherWithCounts[]>(initialResearchers);
	const [isDeleting, setIsDeleting] = useState<string | null>(null);

	const handleDeleteClick = async (
		researcherId: string,
		researcherName: string
	) => {
		if (
			window.confirm(
				`Are you sure you want to delete ${researcherName}? This action cannot be undone.`
			)
		) {
			setIsDeleting(researcherId);
			try {
				const response = await fetch(`/api/researchers/${researcherId}`, {
					method: 'DELETE',
				});

				if (response.ok) {
					// Remove the researcher from the local state
					setResearchers(prev => prev.filter(r => r.id !== researcherId));
					console.log('Researcher deleted successfully');
				} else {
					const error = await response.json();
					alert(error.error || 'Failed to delete researcher');
				}
			} catch (error) {
				console.error('Error deleting researcher:', error);
				alert('An error occurred while deleting the researcher');
			} finally {
				setIsDeleting(null);
			}
		}
	};

	return (
		<div className='space-y-8'>
			{/* Header */}
			<div className='flex items-center justify-between'>
				<div>
					<h1 className='text-3xl font-bold'>Researchers</h1>
					<p className='text-muted-foreground'>
						Manage researchers and their experiment permissions.
					</p>
				</div>

				<Link key='add-researcher' href='/researchers/add'>
					<Button
						className='bg-blue-100 text-blue-800 hover:bg-blue-200 hover:text-blue-800'
						onClick={onAddResearcherClick}>
						<Plus className='mr-2 h-4 w-4' />
						Add Researcher
					</Button>
				</Link>
			</div>

			{/* Researcher overview */}
			<Card>
				<CardHeader>
					<CardTitle>Researcher Overview</CardTitle>
					<CardDescription>
						View and manage all researchers. ({researchers.length} total)
					</CardDescription>
				</CardHeader>

				<CardContent>
					{researchers.length === 0 ? (
						<div className='text-center py-8'>
							<div className='text-muted-foreground mb-4'>
								No researchers found
							</div>
							<Link href='/researchers/add'>
								<Button>
									<Plus className='mr-2 h-4 w-4' />
									Add First Researcher
								</Button>
							</Link>
						</div>
					) : (
						<Table>
							<TableHeader>
								<TableRow>
									<TableHead>Name</TableHead>
									<TableHead>Experiments</TableHead>
									<TableHead>Joined</TableHead>
									<TableHead className='text-right'>Actions</TableHead>
								</TableRow>
							</TableHeader>
							<TableBody>
								{researchers.map(researcher => (
									<TableRow key={researcher.id}>
										<TableCell>
											{/* Name */}
											<div>
												<div className='font-medium'>
													{researcher.firstName} {researcher.lastName}
												</div>
												<div className='text-sm text-muted-foreground'>
													ID: {researcher.id.substring(0, 8)}...
												</div>
											</div>
										</TableCell>
										<TableCell>
											{/* Number of experiments */}
											<Badge variant='outline'>
												{researcher.experimentCount}
											</Badge>
										</TableCell>
										<TableCell>
											{/* Joined date */}
											{formatDate(researcher.createdAt, false)}
										</TableCell>
										<TableCell>
											{/* Actions */}
											<div className='flex justify-end space-x-2'>
												<Tooltip>
													<TooltipTrigger asChild>
														<Button
															variant='ghost'
															size='sm'
															onClick={() => onEditClick(researcher.id)}>
															<Edit className='h-4 w-4' />
														</Button>
													</TooltipTrigger>
													<TooltipContent>
														<p>
															Edit{' '}
															{`${researcher.firstName} ${researcher.lastName}`}
														</p>
													</TooltipContent>
												</Tooltip>

												<Tooltip>
													<TooltipTrigger asChild>
														<Button
															variant='ghost'
															size='sm'
															onClick={() =>
																handleDeleteClick(
																	researcher.id,
																	`${researcher.firstName} ${researcher.lastName}`
																)
															}
															disabled={isDeleting === researcher.id}
															className='text-red-600 hover:text-red-700 hover:bg-red-50 disabled:opacity-50'>
															{isDeleting === researcher.id ? (
																<div className='h-4 w-4 animate-spin rounded-full border-2 border-red-600 border-t-transparent' />
															) : (
																<Trash2 className='h-4 w-4' />
															)}
														</Button>
													</TooltipTrigger>
													<TooltipContent>
														<p>
															Delete{' '}
															{`${researcher.firstName} ${researcher.lastName}`}
														</p>
													</TooltipContent>
												</Tooltip>
											</div>
										</TableCell>
									</TableRow>
								))}
							</TableBody>
						</Table>
					)}
				</CardContent>
			</Card>
		</div>
	);
}

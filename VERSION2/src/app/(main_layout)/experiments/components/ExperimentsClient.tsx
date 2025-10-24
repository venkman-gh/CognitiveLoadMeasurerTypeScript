'use client';

import {useState} from 'react';
import {
    Card,
    CardContent,
    CardDescription,
    CardHeader,
    CardTitle,
} from '@/components/ui/card';
import {Badge} from '@/components/ui/badge';
import {
    Table,
    TableBody,
    TableCell,
    TableHead,
    TableHeader,
    TableRow,
} from '@/components/ui/table';
import {
    Select,
    SelectContent,
    SelectItem,
    SelectTrigger,
    SelectValue,
} from '@/components/ui/select';
import {Filter, Users} from 'lucide-react';
import type {
    ExperimentWithResearcher,
    Researcher,
} from '@/lib/database/models';
import AddExperimentDialog from '@/app/(main_layout)/experiments/components/AddExperimentDialog';
import ExperimentActionDialogs from '@/app/(main_layout)/experiments/components/ExperimentActionDialogs';

interface ExperimentsClientProps {
    initialExperiments: ExperimentWithResearcher[];
    researchers: Researcher[];
}

export default function ExperimentsClient({
                                              initialExperiments,
                                              researchers,
                                          }: ExperimentsClientProps) {
    const [experiments, setExperiments] = useState<ExperimentWithResearcher[]>(initialExperiments);
    const [selectedState, setSelectedState] = useState<string>('all');
    const [selectedResearcher, setSelectedResearcher] = useState<string>('all');
    const filteredExperiments = experiments.filter(exp => {
        if (selectedState === 'active' && exp.isCompleted) return false;
        if (selectedState === 'completed' && !exp.isCompleted) return false;
        if (selectedResearcher !== 'all' && exp.createdBy !== selectedResearcher)
            return false;
        return true;
    });

    function handleExperimentAdded(newExperiment: ExperimentWithResearcher) {
        setExperiments(prev => [...prev, newExperiment]);
    }

    function handleExperimentUpdated(updatedExperiment: ExperimentWithResearcher) {
        setExperiments(prev =>
            prev.map(exp =>
                exp.id === updatedExperiment.id ? updatedExperiment : exp
            )
        )
    }

    function handleExperimentDeleted(deletedExperiment: ExperimentWithResearcher) {
        setExperiments(prev =>
            prev.filter(exp => exp.id !== deletedExperiment.id)
        );
    }

    return (
        <div className='space-y-8'>
            {/* Header */}
            <div className='flex items-center justify-between'>
                <div>
                    <h1 className='text-3xl font-bold'>Experiments</h1>
                    <p className='text-muted-foreground'>
                        Create and manage experiments with tasks and participants
                    </p>
                </div>

                <div>
                    <AddExperimentDialog
                        researchers={researchers}
                        onExperimentAdded={handleExperimentAdded}
                    />
                </div>
            </div>

            {/* Experiment overview */}
            <Card>
                <CardHeader>
                    <CardTitle>Browse experiments</CardTitle>
                    <CardDescription>
                        There {experiments.length === 1 ? 'is ' : 'are '}
                        <b>{experiments.length}</b> experiment
                        {experiments.length === 1 ? '' : 's'} in your library.
                    </CardDescription>
                </CardHeader>

                <CardContent>
                    {/* Filters */}
                    <div className='flex items-center space-x-4 mb-6'>
                        {/* Status */}
                        <div className='flex items-center space-x-2'>
                            <Filter className='h-4 w-4'/>
                            <Select
                                value={selectedState}
                                onValueChange={setSelectedState}>
                                <SelectTrigger className='w-36'>
                                    <SelectValue/>
                                </SelectTrigger>

                                <SelectContent>
                                    <SelectItem value='all'>All</SelectItem>
                                    <SelectItem value='active'>Active</SelectItem>
                                    <SelectItem value='completed'>Completed</SelectItem>
                                </SelectContent>
                            </Select>
                        </div>

                        {/* Researcher */}
                        <div className='flex items-center space-x-2'>
                            <Users className='h-4 w-4'/>
                            <Select
                                value={selectedResearcher}
                                onValueChange={setSelectedResearcher}>
                                <SelectTrigger className='w-36'>
                                    <SelectValue/>
                                </SelectTrigger>

                                <SelectContent>
                                    <SelectItem value='all'>All Researchers</SelectItem>
                                    {researchers.map(researcher => (
                                        <SelectItem key={researcher.id} value={researcher.id}>
                                            {researcher.firstName} {researcher.lastName}
                                        </SelectItem>
                                    ))}
                                </SelectContent>
                            </Select>
                        </div>
                    </div>

                    {experiments.length === 0
                        ? (<div className='text-center py-8'>
                            <div className='text-muted-foreground mb-4'>
                                No experiments exist
                            </div>
                            <AddExperimentDialog
                                researchers={researchers}
                                onExperimentAdded={handleExperimentAdded}
                            />
                        </div>)
                        : (filteredExperiments.length === 0
                                ? (<div className='text-center py-8'>
                                    <p className='text-muted-foreground'>
                                        No experiments found matching your search.
                                    </p>
                                </div>)
                                : (<Table>
                                    <TableHeader>
                                        <TableRow>
                                            <TableHead>Experiment</TableHead>
                                            <TableHead>Researcher</TableHead>
                                            <TableHead>Status</TableHead>
                                            <TableHead>Participants</TableHead>
                                            <TableHead>Tasks</TableHead>
                                            <TableHead>Complexity</TableHead>
                                            <TableHead className='text-right'>Actions</TableHead>
                                        </TableRow>
                                    </TableHeader>

                                    <TableBody>
                                        {filteredExperiments.map(experiment => (
                                            <TableRow key={experiment.id}>
                                                <TableCell>
                                                    <div>
                                                        <div className='font-medium'>{experiment.title}</div>
                                                        <div
                                                            className='text-sm text-muted-foreground truncate max-w-[200px]'>
                                                            {experiment.description}
                                                        </div>
                                                    </div>
                                                </TableCell>
                                                <TableCell>
                                                    {experiment.researcher.firstName}{' '}
                                                    {experiment.researcher.lastName}
                                                </TableCell>
                                                <TableCell>
                                                    <Badge
                                                        variant={experiment.isCompleted ? 'secondary' : 'default'}>
                                                        {experiment.isCompleted ? 'Completed' : 'Active'}
                                                    </Badge>
                                                </TableCell>
                                                <TableCell>
                                                    <Badge variant='outline'>
                                                        {experiment.participantCount || 0}
                                                    </Badge>
                                                </TableCell>
                                                <TableCell>
                                                    <Badge variant='outline'>{experiment.taskCount || 0}</Badge>
                                                </TableCell>
                                                <TableCell>
                                                    <Badge variant='outline'>
                                                        {experiment.gridComplexityBaselineSize}
                                                    </Badge>
                                                </TableCell>
                                                <TableCell>
                                                    <div className='flex justify-end space-x-2'>
                                                        <ExperimentActionDialogs
                                                            experiment={experiment}
                                                            researchers={researchers}
                                                            onExperimentUpdated={handleExperimentUpdated}
                                                            onExperimentDeleted={handleExperimentDeleted}
                                                        />
                                                    </div>
                                                </TableCell>
                                            </TableRow>
                                        ))}
                                    </TableBody>
                                </Table>)
                        )}
                </CardContent>
            </Card>
        </div>
    );
}

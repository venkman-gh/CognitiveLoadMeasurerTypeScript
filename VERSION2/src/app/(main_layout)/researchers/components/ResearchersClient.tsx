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
import type {ResearcherWithCounts} from '@/lib/database/models';
import {formatDate} from '@/lib/utils';
import AddResearcherDialog from '@/app/(main_layout)/researchers/components/AddResearcherDialog';
import ResearcherActionDialogs from '@/app/(main_layout)/researchers/components/ResearcherActionDialogs';
import {Search} from "lucide-react";
import {Input} from "@/components/ui/input";

interface ResearchersClientProps {
    initialResearchers: ResearcherWithCounts[];
}

export default function ResearchersClient({initialResearchers}: ResearchersClientProps) {
    const [researchers, setResearchers] = useState<ResearcherWithCounts[]>(initialResearchers);
    const [searchTerm, setSearchTerm] = useState('');
    const filteredResearchers = researchers.filter(researcher =>
        researcher.firstName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        researcher.lastName.toLowerCase().includes(searchTerm.toLowerCase())
    );

    function handleResearcherAdded(newResearcher: ResearcherWithCounts) {
        setResearchers(prev => [...prev, newResearcher]);
    }

    function handleResearcherUpdated(updatedResearcher: ResearcherWithCounts) {
        setResearchers(prev =>
            prev.map(researcher =>
                researcher.id === updatedResearcher.id ? updatedResearcher : researcher
            )
        )
    }

    function handleResearcherDeleted(deletedResearcher: ResearcherWithCounts) {
        setResearchers(prev =>
            prev.filter(researcher => researcher.id !== deletedResearcher.id)
        );
    }

    return (
        <div className='space-y-8'>
            {/* Header */}
            <div className='flex items-center justify-between'>
                <div>
                    <h1 className='text-3xl font-bold'>Researchers</h1>
                    <p className='text-muted-foreground'>
                        Create and manage researchers
                    </p>
                </div>

                <div>
                    <AddResearcherDialog onResearcherAdded={handleResearcherAdded}/>
                </div>
            </div>

            {/* Researcher overview */}
            <Card>
                <CardHeader>
                    <CardTitle>Browse researchers</CardTitle>
                    <CardDescription>
                        There {researchers.length === 1 ? 'is ' : 'are '}
                        <b>{researchers.length}</b> researcher
                        {researchers.length === 1 ? '' : 's'} in the system.
                    </CardDescription>
                </CardHeader>

                <CardContent>
                    {/* Filters */}
                    <div className='flex items-center space-x-2 mb-6'>
                        <Search className='h-4 w-4'/>
                        <Input
                            placeholder='Search researchers by name...'
                            value={searchTerm}
                            onChange={e => setSearchTerm(e.target.value)}
                            className='max-w-sm'
                        />
                    </div>

                    {researchers.length === 0
                        ? (<div className='text-center py-8'>
                            <div className='text-muted-foreground mb-4'>
                                No researchers exist
                            </div>
                            <AddResearcherDialog onResearcherAdded={handleResearcherAdded}/>
                        </div>)
                        : (filteredResearchers.length === 0
                                ? (<div className='text-center py-8'>
                                    <p className='text-muted-foreground'>
                                        No researchers found matching your search.
                                    </p>
                                </div>)
                                : (<Table>
                                    <TableHeader>
                                        <TableRow>
                                            <TableHead>Name</TableHead>
                                            <TableHead>Experiments</TableHead>
                                            <TableHead>Joined</TableHead>
                                            <TableHead className='text-right'>Actions</TableHead>
                                        </TableRow>
                                    </TableHeader>

                                    <TableBody>
                                        {filteredResearchers.map(researcher => (
                                            <TableRow key={researcher.id}>
                                                <TableCell>{researcher.firstName} {researcher.lastName}</TableCell>
                                                <TableCell>
                                                    <Badge variant='outline'>
                                                        {researcher.experimentCount}
                                                    </Badge>
                                                </TableCell>
                                                <TableCell>{formatDate(researcher.createdAt, false)}</TableCell>
                                                <TableCell>
                                                    <div className='flex justify-end'>
                                                        <ResearcherActionDialogs
                                                            researcher={researcher}
                                                            onResearcherUpdated={handleResearcherUpdated}
                                                            onResearcherDeleted={handleResearcherDeleted}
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

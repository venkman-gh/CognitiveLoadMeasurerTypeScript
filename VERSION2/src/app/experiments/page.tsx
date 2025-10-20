'use client';

import {useState} from "react";
import {Card, CardContent, CardDescription, CardHeader, CardTitle} from "@/components/ui/card";
import {Button} from "@/components/ui/button";
import {Badge} from "@/components/ui/badge";
import {Table, TableBody, TableCell, TableHead, TableHeader, TableRow} from "@/components/ui/table";
import {Tabs, TabsContent, TabsList, TabsTrigger} from "@/components/ui/tabs";
import {Select, SelectContent, SelectItem, SelectTrigger, SelectValue} from "@/components/ui/select";
import {mockExperiments, mockResearchers, getResearcherById} from "@/lib/mockData";
import {Plus, Play, Users, Eye, BarChart3, Filter, Edit} from "lucide-react";
import Link from "next/link";
import {Tooltip, TooltipContent, TooltipTrigger} from "@/components/ui/tooltip";

function onAddExperimentClick() {
    // Implement add experiment functionality here
    console.log("Add Experiment button clicked");
}

function onViewClick(experimentId: string) {
    // Implement view functionality here
    console.log("View experiment with ID:", experimentId);
}

function onEditClick(experimentId: string) {
    // Implement edit functionality here
    console.log("Edit experiment with ID:", experimentId);
}

function onPlayClick(experimentId: string) {
    // Implement play functionality here
    console.log("Play experiment with ID:", experimentId);
}

function onStatsClick(experimentId: string) {
    // Implement stats functionality here
    console.log("View stats for experiment with ID:", experimentId);
}

function ActionButtons(experimentId: string, experimentIsCompleted: boolean) {
    return (
        <div>
            <Tooltip>
                <TooltipTrigger asChild>
                    <Button
                        variant="ghost"
                        size="sm"
                        onClick={() => onViewClick(experimentId)}>
                        <Eye className="h-4 w-4"/>
                    </Button>
                </TooltipTrigger>
                <TooltipContent>
                    <p>Preview experiment</p>
                </TooltipContent>
            </Tooltip>

            <Tooltip>
                <TooltipTrigger asChild>
                    <Button
                        variant="ghost"
                        size="sm"
                        onClick={() => onEditClick(experimentId)}>
                        <Edit className="h-4 w-4"/>
                    </Button>
                </TooltipTrigger>
                <TooltipContent>
                    <p>Edit experiment</p>
                </TooltipContent>
            </Tooltip>

            <Tooltip>
                <TooltipTrigger asChild>
                    <Button
                        variant="ghost"
                        size="sm"
                        onClick={() => experimentIsCompleted ? onStatsClick(experimentId) : onPlayClick(experimentId)}
                        className={experimentIsCompleted ? "text-blue-600" : "text-green-600"}>
                        {experimentIsCompleted ? <BarChart3 className="h-4 w-4"/> : <Play className="h-4 w-4"/>}
                    </Button>
                </TooltipTrigger>
                <TooltipContent>
                    {experimentIsCompleted ? <p>View experiment stats</p> : <p>Start experiment</p>}
                </TooltipContent>
            </Tooltip>
        </div>
    )
}

export default function ExperimentsPage() {
    const [filterBy, setFilterBy] = useState<string>("all");
    const [selectedResearcher, setSelectedResearcher] = useState<string>("all");

    const filteredExperiments = mockExperiments.filter(exp => {
        if (filterBy === "active" && exp.isCompleted) return false;
        if (filterBy === "completed" && !exp.isCompleted) return false;
        if (selectedResearcher !== "all" && exp.createdBy !== selectedResearcher) return false;
        return true;
    });

    return (
        <div className="space-y-8">
            {/* Header */}
            <div className="flex items-center justify-between">
                <div>
                    <h1 className="text-3xl font-bold">Experiments</h1>
                    <p className="text-muted-foreground">
                        Create and manage cognitive load experiments with tasks and participants.
                    </p>
                </div>

                <Link key="add-experiment" href="/experiments/add">
                    <Button
                        className='bg-red-100 text-red-800 hover:bg-red-200 hover:text-red-800'
                        onClick={onAddExperimentClick}>
                        <Plus className="mr-2 h-4 w-4"/>
                        Add Experiment
                    </Button>
                </Link>
            </div>

            {/* Experiment overview*/}
            <Card>
                <CardHeader>
                    <CardTitle>Experiment Overview</CardTitle>
                    <CardDescription>View and manage all experiments. Filter by status or researcher.</CardDescription>
                </CardHeader>

                <CardContent>
                    {/* Filters */}
                    <div className="flex items-center space-x-4 mb-6">
                        {/* Status */}
                        <div className="flex items-center space-x-2">
                            <Filter className="h-4 w-4"/>

                            <Select value={filterBy} onValueChange={setFilterBy}>
                                <SelectTrigger className="w-32">
                                    <SelectValue/>
                                </SelectTrigger>

                                <SelectContent>
                                    <SelectItem value="all">All</SelectItem>
                                    <SelectItem value="active">Active</SelectItem>
                                    <SelectItem value="completed">Completed</SelectItem>
                                </SelectContent>
                            </Select>
                        </div>

                        {/* Researcher */}
                        <div className="flex items-center space-x-2">
                            <Users className="h-4 w-4"/>

                            <Select value={selectedResearcher} onValueChange={setSelectedResearcher}>
                                <SelectTrigger className="w-48">
                                    <SelectValue/>
                                </SelectTrigger>

                                <SelectContent>
                                    <SelectItem value="all">All Researchers</SelectItem>
                                    {mockResearchers.map((researcher) => (
                                        <SelectItem key={researcher.id} value={researcher.id}>
                                            {researcher.firstName} {researcher.lastName}
                                        </SelectItem>
                                    ))}
                                </SelectContent>
                            </Select>
                        </div>
                    </div>

                    <Tabs defaultValue="table" className="w-full">
                        <TabsList>
                            <TabsTrigger value="table">Table View</TabsTrigger>
                            <TabsTrigger value="cards">Card View</TabsTrigger>
                        </TabsList>

                        {/* Table view */}
                        <TabsContent value="table" className="mt-6">
                            <Table>
                                <TableHeader>
                                    <TableRow>
                                        <TableHead>Experiment</TableHead>
                                        <TableHead>Researcher</TableHead>
                                        {/*<TableHead>Status</TableHead>*/}
                                        <TableHead>Participants</TableHead>
                                        <TableHead>Tasks</TableHead>
                                        <TableHead>Complexity</TableHead>
                                        <TableHead className="text-right">Actions</TableHead>
                                    </TableRow>
                                </TableHeader>
                                <TableBody>
                                    {filteredExperiments.map((experiment) => {
                                        const researcher = getResearcherById(experiment.createdBy);
                                        return (
                                            <TableRow key={experiment.id}>
                                                <TableCell> {/* Experiment */}
                                                    <div>
                                                        <div className="font-medium">{experiment.title}</div>
                                                        <div
                                                            className="text-sm text-muted-foreground truncate max-w-[200px]">{experiment.description}</div>
                                                    </div>
                                                </TableCell>
                                                <TableCell> {/* Researcher */}
                                                    {researcher?.firstName} {researcher?.lastName}
                                                </TableCell>
                                                {/*<TableCell> /!* Status *!/*/}
                                                {/*    <Badge variant={experiment.isCompleted ? "secondary" : "default"}>*/}
                                                {/*        {experiment.isCompleted ? "Completed" : "Active"}*/}
                                                {/*    </Badge>*/}
                                                {/*</TableCell>*/}
                                                <TableCell> {/* Participants */}
                                                    <Badge variant="outline">{experiment.participantCount || 0}</Badge>
                                                </TableCell>
                                                <TableCell> {/* Tasks */}
                                                    <Badge variant="outline">{experiment.taskCount || 0}</Badge>
                                                </TableCell>
                                                <TableCell> {/* Complexity */}
                                                    <Badge variant="outline">{experiment.gridComplexityScore || 0}</Badge>
                                                </TableCell>
                                                <TableCell> {/* Actions */}
                                                    <div className="flex justify-end space-x-2">
                                                        {ActionButtons(experiment.id, experiment.isCompleted)}
                                                    </div>
                                                </TableCell>
                                            </TableRow>
                                        );
                                    })}
                                </TableBody>
                            </Table>
                        </TabsContent>

                        {/* Card view */}
                        <TabsContent value="cards" className="mt-6">
                            <div className="grid gap-6 md:grid-cols-2 lg:grid-cols-3">
                                {filteredExperiments.map((experiment) => {
                                    const researcher = getResearcherById(experiment.createdBy);

                                    return (
                                        <Card key={experiment.id} className="overflow-hidden">
                                            <CardHeader>
                                                <CardTitle className="text-lg">{experiment.title}</CardTitle>
                                                <CardDescription
                                                    className="text-sm">by {researcher?.firstName} {researcher?.lastName}
                                                </CardDescription>
                                            </CardHeader>

                                            <CardContent className="space-y-4">
                                                <CardDescription className="text-sm text-clamp-2">
                                                    {experiment.description}
                                                </CardDescription>

                                                <div className="grid grid-cols-3 gap-4 text-center">
                                                    <div>
                                                        <div className="text-lg font-bold">{experiment.participantCount || 0}</div>
                                                        <div className="text-xs text-muted-foreground">Participants</div>
                                                    </div>
                                                    <div>
                                                        <div className="text-lg font-bold">{experiment.taskCount || 0}</div>
                                                        <div className="text-xs text-muted-foreground">Tasks</div>
                                                    </div>
                                                    <div>
                                                        <div className="text-lg font-bold">{experiment.gridComplexityScore || 0}</div>
                                                        <div className="text-xs text-muted-foreground">Complexity</div>
                                                    </div>
                                                </div>

                                                <div className="flex justify-end space-x-1">
                                                    {ActionButtons(experiment.id, experiment.isCompleted)}
                                                </div>
                                            </CardContent>
                                        </Card>
                                    );
                                })}
                            </div>
                        </TabsContent>
                    </Tabs>

                    {filteredExperiments.length === 0 && (
                        <div className="text-center py-12">
                            <p className="text-muted-foreground">No experiments found matching your filters.</p>
                        </div>
                    )}
                </CardContent>
            </Card>
        </div>
    );
}
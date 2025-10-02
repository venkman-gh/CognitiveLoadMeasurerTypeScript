'use client';

import { useState } from "react";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { mockExperiments, mockResearchers, getResearcherById } from "@/lib/mockData";
import { formatDate } from "@/lib/utils";
import { Plus, Play, Pause, Settings, Users, Eye, BarChart3, Filter } from "lucide-react";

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
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold tracking-tight">Experiments</h1>
          <p className="text-muted-foreground">
            Create and manage cognitive load experiments with tasks and participants.
          </p>
        </div>
        <Button>
          <Plus className="mr-2 h-4 w-4" />
          New Experiment
        </Button>
      </div>

      {/* Summary Stats */}
      <div className="grid gap-6 md:grid-cols-4">
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium">Total Experiments</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">{mockExperiments.length}</div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium">Active</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold text-green-600">
              {mockExperiments.filter(e => !e.isCompleted).length}
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium">Completed</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold text-blue-600">
              {mockExperiments.filter(e => e.isCompleted).length}
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium">Total Participants</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">
              {mockExperiments.reduce((sum, exp) => sum + (exp.participantCount || 0), 0)}
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Filters and Controls */}
      <Card>
        <CardHeader>
          <CardTitle>Experiment Overview</CardTitle>
          <CardDescription>
            View and manage all experiments. Filter by status or researcher.
          </CardDescription>
        </CardHeader>
        <CardContent>
          <div className="flex items-center space-x-4 mb-6">
            <div className="flex items-center space-x-2">
              <Filter className="h-4 w-4" />
              <Select value={filterBy} onValueChange={setFilterBy}>
                <SelectTrigger className="w-32">
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="all">All</SelectItem>
                  <SelectItem value="active">Active</SelectItem>
                  <SelectItem value="completed">Completed</SelectItem>
                </SelectContent>
              </Select>
            </div>

            <div className="flex items-center space-x-2">
              <Users className="h-4 w-4" />
              <Select value={selectedResearcher} onValueChange={setSelectedResearcher}>
                <SelectTrigger className="w-48">
                  <SelectValue />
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

            <TabsContent value="table" className="mt-6">
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Experiment</TableHead>
                    <TableHead>Researcher</TableHead>
                    <TableHead>Status</TableHead>
                    <TableHead>Participants</TableHead>
                    <TableHead>Tasks</TableHead>
                    <TableHead>Complexity</TableHead>
                    <TableHead>Created</TableHead>
                    <TableHead className="text-right">Actions</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {filteredExperiments.map((experiment) => {
                    const researcher = getResearcherById(experiment.createdBy);
                    return (
                      <TableRow key={experiment.id}>
                        <TableCell>
                          <div>
                            <div className="font-medium">{experiment.title}</div>
                            <div className="text-sm text-muted-foreground truncate max-w-[200px]">
                              {experiment.description}
                            </div>
                          </div>
                        </TableCell>
                        <TableCell>
                          {researcher?.firstName} {researcher?.lastName}
                        </TableCell>
                        <TableCell>
                          <Badge variant={experiment.isCompleted ? "secondary" : "default"}>
                            {experiment.isCompleted ? "Completed" : "Active"}
                          </Badge>
                        </TableCell>
                        <TableCell>
                          <Badge variant="outline">{experiment.participantCount || 0}</Badge>
                        </TableCell>
                        <TableCell>
                          <Badge variant="outline">{experiment.taskCount || 0}</Badge>
                        </TableCell>
                        <TableCell>
                          <Badge variant="outline">{experiment.gridComplexityScore || 0}</Badge>
                        </TableCell>
                        <TableCell>{formatDate(experiment.createdAt)}</TableCell>
                        <TableCell className="text-right">
                          <div className="flex justify-end space-x-2">
                            <Button variant="ghost" size="sm">
                              <Eye className="h-4 w-4" />
                            </Button>
                            <Button variant="ghost" size="sm">
                              <Settings className="h-4 w-4" />
                            </Button>
                            <Button 
                              variant="ghost" 
                              size="sm"
                              className={experiment.isCompleted ? "text-blue-600" : "text-green-600"}
                            >
                              {experiment.isCompleted ? <BarChart3 className="h-4 w-4" /> : <Play className="h-4 w-4" />}
                            </Button>
                          </div>
                        </TableCell>
                      </TableRow>
                    );
                  })}
                </TableBody>
              </Table>
            </TabsContent>

            <TabsContent value="cards" className="mt-6">
              <div className="grid gap-6 md:grid-cols-2 lg:grid-cols-3">
                {filteredExperiments.map((experiment) => {
                  const researcher = getResearcherById(experiment.createdBy);
                  return (
                    <Card key={experiment.id} className="overflow-hidden">
                      <CardHeader className="pb-4">
                        <div className="flex items-start justify-between">
                          <div className="space-y-1">
                            <CardTitle className="text-lg">{experiment.title}</CardTitle>
                            <CardDescription className="text-sm">
                              by {researcher?.firstName} {researcher?.lastName}
                            </CardDescription>
                          </div>
                          <Badge variant={experiment.isCompleted ? "secondary" : "default"}>
                            {experiment.isCompleted ? "Completed" : "Active"}
                          </Badge>
                        </div>
                      </CardHeader>
                      <CardContent className="space-y-4">
                        <p className="text-sm text-muted-foreground line-clamp-2">
                          {experiment.description}
                        </p>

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

                        <div className="flex justify-between items-center pt-2">
                          <span className="text-xs text-muted-foreground">
                            {formatDate(experiment.createdAt)}
                          </span>
                          <div className="flex space-x-1">
                            <Button variant="ghost" size="sm">
                              <Eye className="h-4 w-4" />
                            </Button>
                            <Button variant="ghost" size="sm">
                              <Settings className="h-4 w-4" />
                            </Button>
                            <Button 
                              variant="ghost" 
                              size="sm"
                              className={experiment.isCompleted ? "text-blue-600" : "text-green-600"}
                            >
                              {experiment.isCompleted ? <BarChart3 className="h-4 w-4" /> : <Play className="h-4 w-4" />}
                            </Button>
                          </div>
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
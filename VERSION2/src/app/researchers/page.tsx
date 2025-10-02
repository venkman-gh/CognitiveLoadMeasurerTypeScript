import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
import { mockResearchers, mockExperiments } from "@/lib/mockData";
import { formatDate } from "@/lib/utils";
import { Plus, Edit, Trash2 } from "lucide-react";

export default function ResearchersPage() {
  const getResearcherExperimentCount = (researcherId: string) => {
    return mockExperiments.filter(exp => exp.createdBy === researcherId).length;
  };

  return (
    <div className="space-y-8">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold tracking-tight">Researchers</h1>
          <p className="text-muted-foreground">
            Manage researchers and their experiment permissions.
          </p>
        </div>
        <Button>
          <Plus className="mr-2 h-4 w-4" />
          Add Researcher
        </Button>
      </div>

      {/* Summary Cards */}
      <div className="grid gap-6 md:grid-cols-3">
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium">Total Researchers</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">{mockResearchers.length}</div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium">Active Experiments</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">
              {mockExperiments.filter(e => !e.isCompleted).length}
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium">Completed Experiments</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">
              {mockExperiments.filter(e => e.isCompleted).length}
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Researchers Table */}
      <Card>
        <CardHeader>
          <CardTitle>All Researchers</CardTitle>
          <CardDescription>
            View and manage all researchers in your organization.
          </CardDescription>
        </CardHeader>
        <CardContent>
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Name</TableHead>
                <TableHead>Experiments</TableHead>
                <TableHead>Joined</TableHead>
                <TableHead>Last Updated</TableHead>
                <TableHead className="text-right">Actions</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {mockResearchers.map((researcher) => {
                const experimentCount = getResearcherExperimentCount(researcher.id);
                return (
                  <TableRow key={researcher.id}>
                    <TableCell>
                      <div>
                        <div className="font-medium">
                          {researcher.firstName} {researcher.lastName}
                        </div>
                        <div className="text-sm text-muted-foreground">
                          ID: {researcher.id.substring(0, 8)}...
                        </div>
                      </div>
                    </TableCell>
                    <TableCell>
                      <Badge variant="outline">{experimentCount}</Badge>
                    </TableCell>
                    <TableCell>{formatDate(researcher.createdAt)}</TableCell>
                    <TableCell>
                      {researcher.updatedAt === "0001-01-01 00:00:00" || researcher.updatedAt === "2025-01-01T00:00:00.000Z" 
                        ? "Never" 
                        : formatDate(researcher.updatedAt)
                      }
                    </TableCell>
                    <TableCell className="text-right">
                      <div className="flex justify-end space-x-2">
                        <Button variant="ghost" size="sm">
                          <Edit className="h-4 w-4" />
                        </Button>
                        <Button variant="ghost" size="sm">
                          <Trash2 className="h-4 w-4" />
                        </Button>
                      </div>
                    </TableCell>
                  </TableRow>
                );
              })}
            </TableBody>
          </Table>
        </CardContent>
      </Card>

      {/* Recent Activity */}
      <Card>
        <CardHeader>
          <CardTitle>Recent Activity</CardTitle>
          <CardDescription>
            Latest researcher activities and experiment updates.
          </CardDescription>
        </CardHeader>
        <CardContent>
          <div className="space-y-4">
            {mockExperiments.slice(0, 5).map((experiment) => {
              const researcher = mockResearchers.find(r => r.id === experiment.createdBy);
              return (
                <div key={experiment.id} className="flex items-center justify-between p-3 border rounded-lg">
                  <div>
                    <p className="font-medium">{experiment.title}</p>
                    <p className="text-sm text-muted-foreground">
                      Created by {researcher?.firstName} {researcher?.lastName} • {formatDate(experiment.createdAt)}
                    </p>
                  </div>
                  <Badge variant={experiment.isCompleted ? "secondary" : "default"}>
                    {experiment.isCompleted ? "Completed" : "Active"}
                  </Badge>
                </div>
              );
            })}
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
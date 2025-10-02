import Link from "next/link";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { mockResearchers, mockExperiments, mockShapeImages, mockTasks } from "@/lib/mockData";
import { Users, Shapes, FlaskConical, CheckSquare, Plus } from "lucide-react";

export default function Home() {
  const stats = {
    researchers: mockResearchers.length,
    experiments: mockExperiments.length,
    shapes: mockShapeImages.length,
    tasks: mockTasks.length,
    activeExperiments: mockExperiments.filter(e => !e.isCompleted).length,
    completedExperiments: mockExperiments.filter(e => e.isCompleted).length,
  };

  return (
    <div className="space-y-8">
      <div>
        <h1 className="text-3xl font-bold tracking-tight">Dashboard</h1>
        <p className="text-muted-foreground">
          Welcome to the Cognitive Load Measurer. Manage your research experiments, tasks, and participants.
        </p>
      </div>

      {/* Stats Cards */}
      <div className="grid gap-6 md:grid-cols-2 lg:grid-cols-4">
        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm font-medium">Researchers</CardTitle>
            <Users className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">{stats.researchers}</div>
            <p className="text-xs text-muted-foreground">Active researchers</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm font-medium">Experiments</CardTitle>
            <FlaskConical className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">{stats.experiments}</div>
            <div className="flex space-x-2 mt-1">
              <Badge variant="secondary">{stats.activeExperiments} active</Badge>
              <Badge variant="outline">{stats.completedExperiments} completed</Badge>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm font-medium">Shape Library</CardTitle>
            <Shapes className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">{stats.shapes}</div>
            <p className="text-xs text-muted-foreground">SVG shapes available</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm font-medium">Tasks</CardTitle>
            <CheckSquare className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">{stats.tasks}</div>
            <p className="text-xs text-muted-foreground">Task configurations</p>
          </CardContent>
        </Card>
      </div>

      {/* Quick Actions */}
      <div className="grid gap-6 md:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle>Quick Actions</CardTitle>
            <CardDescription>Common tasks to get you started</CardDescription>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="grid gap-2">
              <Link href="/researchers">
                <Button variant="outline" className="w-full justify-start">
                  <Users className="mr-2 h-4 w-4" />
                  Manage Researchers
                </Button>
              </Link>
              <Link href="/experiments">
                <Button variant="outline" className="w-full justify-start">
                  <Plus className="mr-2 h-4 w-4" />
                  Create New Experiment
                </Button>
              </Link>
              <Link href="/shapes">
                <Button variant="outline" className="w-full justify-start">
                  <Shapes className="mr-2 h-4 w-4" />
                  Browse Shape Library
                </Button>
              </Link>
              <Link href="/tasks">
                <Button variant="outline" className="w-full justify-start">
                  <CheckSquare className="mr-2 h-4 w-4" />
                  Configure Tasks
                </Button>
              </Link>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Recent Experiments</CardTitle>
            <CardDescription>Your latest experimental work</CardDescription>
          </CardHeader>
          <CardContent>
            <div className="space-y-4">
              {mockExperiments.slice(0, 3).map((experiment) => (
                <div key={experiment.id} className="flex items-center justify-between p-3 border rounded-lg">
                  <div>
                    <p className="font-medium">{experiment.title}</p>
                    <p className="text-sm text-muted-foreground">
                      {experiment.taskCount} tasks • {experiment.participantCount} participants
                    </p>
                  </div>
                  <Badge variant={experiment.isCompleted ? "secondary" : "default"}>
                    {experiment.isCompleted ? "Completed" : "Active"}
                  </Badge>
                </div>
              ))}
              <Link href="/experiments">
                <Button variant="ghost" className="w-full">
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
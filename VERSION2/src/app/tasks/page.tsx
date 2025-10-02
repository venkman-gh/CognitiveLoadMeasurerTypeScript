'use client';

import { useState } from "react";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle, DialogTrigger } from "@/components/ui/dialog";
import { mockTasks, getTaskWithShapes, mockShapeImages, getShapeImageById } from "@/lib/mockData";
import { formatDate, getContrastColor, decodeSvgData } from "@/lib/utils";
import { Plus, Grid, Play, Settings, Eye, Palette, RotateCcw } from "lucide-react";

export default function TasksPage() {
  const [selectedTask, setSelectedTask] = useState<string | null>(null);

  const renderTaskGrid = (task: typeof mockTasks[0]) => {
    const taskWithShapes = getTaskWithShapes(task.id);
    if (!taskWithShapes) return null;

    const cellSize = 20; // Small size for preview
    const gridWidth = task.columns * cellSize;
    const gridHeight = task.rows * cellSize;

    return (
      <div 
        className="inline-block border rounded"
        style={{ 
          width: Math.min(gridWidth, 200),
          height: Math.min(gridHeight, 150),
          backgroundColor: task.hexBackgroundColor 
        }}
      >
        <div 
          className="grid gap-0"
          style={{ 
            gridTemplateColumns: `repeat(${Math.min(task.columns, 10)}, 1fr)`,
            gridTemplateRows: `repeat(${Math.min(task.rows, 7)}, 1fr)`,
            width: '100%',
            height: '100%'
          }}
        >
          {Array.from({ length: Math.min(task.rows * task.columns, 70) }).map((_, index) => {
            const row = Math.floor(index / Math.min(task.columns, 10));
            const col = index % Math.min(task.columns, 10);
            const isSolution = row === task.solutionRow && col === task.solutionColumn;
            
            return (
              <div
                key={index}
                className="border-[0.5px] border-gray-300/30 flex items-center justify-center text-xs"
                style={{ 
                  color: getContrastColor(task.hexBackgroundColor),
                  backgroundColor: isSolution ? 'rgba(255,255,255,0.3)' : 'transparent'
                }}
              >
                {isSolution && '★'}
              </div>
            );
          })}
        </div>
      </div>
    );
  };

  const renderShapePreview = (shapeId: string, size: number = 32) => {
    const shape = getShapeImageById(shapeId);
    if (!shape) return null;

    const svgString = decodeSvgData(shape.data);
    return (
      <div 
        className="inline-flex items-center justify-center border rounded bg-white"
        style={{ width: size, height: size }}
        dangerouslySetInnerHTML={{ __html: svgString }}
      />
    );
  };

  return (
    <div className="space-y-8">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold tracking-tight">Task Configurations</h1>
          <p className="text-muted-foreground">
            Design and configure cognitive load measurement tasks with grids, shapes, and animations.
          </p>
        </div>
        <Button>
          <Plus className="mr-2 h-4 w-4" />
          Create Task
        </Button>
      </div>

      {/* Summary Stats */}
      <div className="grid gap-6 md:grid-cols-4">
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium">Total Tasks</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">{mockTasks.length}</div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium">Animated Tasks</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold text-blue-600">
              {mockTasks.filter(t => t.enableAnimation).length}
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium">Average Complexity</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold text-orange-600">
              {(mockTasks.reduce((sum, t) => sum + t.complexityScore, 0) / mockTasks.length).toFixed(1)}
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium">Largest Grid</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold text-green-600">
              {Math.max(...mockTasks.map(t => t.rows * t.columns))}
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Tasks Overview */}
      <Card>
        <CardHeader>
          <CardTitle>All Tasks</CardTitle>
          <CardDescription>
            View and manage task configurations. Each task defines a grid-based visual search challenge.
          </CardDescription>
        </CardHeader>
        <CardContent>
          <Tabs defaultValue="table" className="w-full">
            <TabsList>
              <TabsTrigger value="table">Table View</TabsTrigger>
              <TabsTrigger value="cards">Card View</TabsTrigger>
            </TabsList>

            <TabsContent value="table" className="mt-6">
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Task</TableHead>
                    <TableHead>Grid Preview</TableHead>
                    <TableHead>Dimensions</TableHead>
                    <TableHead>Munzner Ranking</TableHead>
                    <TableHead>Animation</TableHead>
                    <TableHead>Complexity</TableHead>
                    <TableHead>Created</TableHead>
                    <TableHead className="text-right">Actions</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {mockTasks.map((task) => (
                    <TableRow key={task.id}>
                      <TableCell>
                        <div>
                          <div className="font-medium">Task #{task.nr}</div>
                          <div className="text-sm text-muted-foreground truncate max-w-[150px]">
                            {task.description}
                          </div>
                        </div>
                      </TableCell>
                      <TableCell>
                        {renderTaskGrid(task)}
                      </TableCell>
                      <TableCell>
                        <Badge variant="outline">{task.rows}×{task.columns}</Badge>
                      </TableCell>
                      <TableCell>
                        <Badge variant="secondary">{task.munznerRankingCsv}</Badge>
                      </TableCell>
                      <TableCell>
                        {task.enableAnimation ? (
                          <Badge variant="default" className="text-xs">
                            <RotateCcw className="w-3 h-3 mr-1" />
                            Enabled
                          </Badge>
                        ) : (
                          <Badge variant="outline" className="text-xs">Static</Badge>
                        )}
                      </TableCell>
                      <TableCell>
                        <Badge variant="outline">{task.complexityScore}</Badge>
                      </TableCell>
                      <TableCell>{formatDate(task.createdAt)}</TableCell>
                      <TableCell className="text-right">
                        <div className="flex justify-end space-x-2">
                          <Dialog>
                            <DialogTrigger asChild>
                              <Button variant="ghost" size="sm">
                                <Eye className="h-4 w-4" />
                              </Button>
                            </DialogTrigger>
                            <DialogContent className="max-w-4xl">
                              <DialogHeader>
                                <DialogTitle>Task #{task.nr} - {task.description}</DialogTitle>
                                <DialogDescription>
                                  Detailed view of task configuration and visual preview.
                                </DialogDescription>
                              </DialogHeader>
                              <TaskDetailView task={task} />
                            </DialogContent>
                          </Dialog>
                          <Button variant="ghost" size="sm">
                            <Settings className="h-4 w-4" />
                          </Button>
                          <Button variant="ghost" size="sm" className="text-green-600">
                            <Play className="h-4 w-4" />
                          </Button>
                        </div>
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </TabsContent>

            <TabsContent value="cards" className="mt-6">
              <div className="grid gap-6 md:grid-cols-2 lg:grid-cols-3">
                {mockTasks.map((task) => {
                  const taskWithShapes = getTaskWithShapes(task.id);
                  return (
                    <Card key={task.id} className="overflow-hidden">
                      <CardHeader className="pb-4">
                        <div className="flex items-start justify-between">
                          <div className="space-y-1">
                            <CardTitle className="text-lg">Task #{task.nr}</CardTitle>
                            <CardDescription className="text-sm line-clamp-2">
                              {task.description}
                            </CardDescription>
                          </div>
                          <Badge variant="outline">{task.complexityScore}</Badge>
                        </div>
                      </CardHeader>
                      <CardContent className="space-y-4">
                        {/* Grid Preview */}
                        <div className="flex justify-center">
                          {renderTaskGrid(task)}
                        </div>

                        {/* Task Info */}
                        <div className="grid grid-cols-2 gap-4 text-sm">
                          <div>
                            <div className="text-muted-foreground">Grid Size</div>
                            <div className="font-medium">{task.rows}×{task.columns}</div>
                          </div>
                          <div>
                            <div className="text-muted-foreground">Solution</div>
                            <div className="font-medium">({task.solutionRow}, {task.solutionColumn})</div>
                          </div>
                          <div>
                            <div className="text-muted-foreground">Ranking</div>
                            <div className="font-medium">{task.munznerRankingCsv}</div>
                          </div>
                          <div>
                            <div className="text-muted-foreground">Animation</div>
                            <div className="font-medium">{task.enableAnimation ? "Yes" : "No"}</div>
                          </div>
                        </div>

                        {/* Shapes */}
                        {taskWithShapes && (
                          <div>
                            <div className="text-sm text-muted-foreground mb-2">Shapes</div>
                            <div className="flex space-x-2">
                              {taskWithShapes.shapes.slice(0, 4).map((shapeConfig) => (
                                <div key={shapeConfig.id} className="relative">
                                  {renderShapePreview(shapeConfig.shapeImageId, 24)}
                                  {shapeConfig.shapeImageId === task.solutionShapeImageId && (
                                    <div className="absolute -top-1 -right-1 w-3 h-3 bg-yellow-400 rounded-full text-xs flex items-center justify-center">
                                      ★
                                    </div>
                                  )}
                                </div>
                              ))}
                              {taskWithShapes.shapes.length > 4 && (
                                <div className="text-xs text-muted-foreground flex items-center">
                                  +{taskWithShapes.shapes.length - 4}
                                </div>
                              )}
                            </div>
                          </div>
                        )}

                        {/* Actions */}
                        <div className="flex justify-between items-center pt-2">
                          <span className="text-xs text-muted-foreground">
                            {formatDate(task.createdAt)}
                          </span>
                          <div className="flex space-x-1">
                            <Button variant="ghost" size="sm">
                              <Eye className="h-4 w-4" />
                            </Button>
                            <Button variant="ghost" size="sm">
                              <Settings className="h-4 w-4" />
                            </Button>
                            <Button variant="ghost" size="sm" className="text-green-600">
                              <Play className="h-4 w-4" />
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
        </CardContent>
      </Card>
    </div>
  );
}

function TaskDetailView({ task }: { task: typeof mockTasks[0] }) {
  const taskWithShapes = getTaskWithShapes(task.id);

  return (
    <div className="space-y-6">
      {/* Task Grid Visualization */}
      <div className="text-center">
        <h3 className="text-lg font-medium mb-4">Grid Preview</h3>
        <div className="inline-block p-4 border rounded-lg bg-gray-50">
          <div 
            className="grid gap-1 mx-auto"
            style={{ 
              gridTemplateColumns: `repeat(${Math.min(task.columns, 20)}, 1fr)`,
              backgroundColor: task.hexBackgroundColor,
              padding: '8px',
              borderRadius: '4px'
            }}
          >
            {Array.from({ length: Math.min(task.rows * task.columns, 400) }).map((_, index) => {
              const row = Math.floor(index / Math.min(task.columns, 20));
              const col = index % Math.min(task.columns, 20);
              const isSolution = row === task.solutionRow && col === task.solutionColumn;
              
              return (
                <div
                  key={index}
                  className="w-4 h-4 border border-gray-300/50 flex items-center justify-center text-xs"
                  style={{ 
                    color: getContrastColor(task.hexBackgroundColor),
                    backgroundColor: isSolution ? 'rgba(255,255,255,0.5)' : 'transparent'
                  }}
                >
                  {isSolution && '★'}
                </div>
              );
            })}
          </div>
        </div>
      </div>

      {/* Task Configuration Details */}
      <div className="grid gap-6 md:grid-cols-2">
        <div>
          <h3 className="text-lg font-medium mb-4">Configuration</h3>
          <div className="space-y-3 text-sm">
            <div className="flex justify-between">
              <span className="text-muted-foreground">Description:</span>
              <span className="font-medium">{task.description}</span>
            </div>
            <div className="flex justify-between">
              <span className="text-muted-foreground">Grid Size:</span>
              <span className="font-medium">{task.rows} × {task.columns}</span>
            </div>
            <div className="flex justify-between">
              <span className="text-muted-foreground">Solution Position:</span>
              <span className="font-medium">({task.solutionRow}, {task.solutionColumn})</span>
            </div>
            <div className="flex justify-between">
              <span className="text-muted-foreground">Background Color:</span>
              <div className="flex items-center space-x-2">
                <div 
                  className="w-4 h-4 rounded border"
                  style={{ backgroundColor: task.hexBackgroundColor }}
                />
                <span className="font-medium">{task.hexBackgroundColor}</span>
              </div>
            </div>
            <div className="flex justify-between">
              <span className="text-muted-foreground">Munzner Ranking:</span>
              <span className="font-medium">{task.munznerRankingCsv}</span>
            </div>
            <div className="flex justify-between">
              <span className="text-muted-foreground">Animation:</span>
              <span className="font-medium">{task.enableAnimation ? "Enabled" : "Disabled"}</span>
            </div>
            <div className="flex justify-between">
              <span className="text-muted-foreground">Complexity Score:</span>
              <span className="font-medium">{task.complexityScore}</span>
            </div>
          </div>
        </div>

        <div>
          <h3 className="text-lg font-medium mb-4">Shapes Used</h3>
          {taskWithShapes && (
            <div className="space-y-4">
              {taskWithShapes.shapes.map((shapeConfig) => {
                const shape = getShapeImageById(shapeConfig.shapeImageId);
                const isSolution = shapeConfig.shapeImageId === task.solutionShapeImageId;
                
                return (
                  <div key={shapeConfig.id} className="flex items-center space-x-3 p-3 border rounded-lg">
                    <div className="w-12 h-12 flex items-center justify-center border rounded bg-white">
                      {shape && (
                        <div dangerouslySetInnerHTML={{ __html: decodeSvgData(shape.data) }} />
                      )}
                    </div>
                    <div className="flex-1">
                      <div className="font-medium">{shape?.filename}</div>
                      <div className="text-sm text-muted-foreground">
                        {task.enableAnimation && `Speed: ${shapeConfig.rotationSpeed}, ${shapeConfig.rotateClockwise ? 'Clockwise' : 'Counter-clockwise'}`}
                        {!task.enableAnimation && 'Static'}
                      </div>
                    </div>
                    {isSolution && (
                      <Badge variant="default" className="text-xs">
                        Solution
                      </Badge>
                    )}
                  </div>
                );
              })}
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
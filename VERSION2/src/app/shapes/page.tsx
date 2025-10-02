'use client';

import { useState } from "react";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Badge } from "@/components/ui/badge";
import { Textarea } from "@/components/ui/textarea";
import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle, DialogTrigger } from "@/components/ui/dialog";
import { mockShapeImages } from "@/lib/mockData";
import { decodeSvgData, formatDate } from "@/lib/utils";
import { Plus, Upload, Edit, Trash2, Search, Eye } from "lucide-react";

export default function ShapesPage() {
  const [searchTerm, setSearchTerm] = useState("");
  const [selectedShape, setSelectedShape] = useState<string | null>(null);

  const filteredShapes = mockShapeImages.filter(shape =>
    shape.filename.toLowerCase().includes(searchTerm.toLowerCase())
  );

  const renderSvg = (base64Data: string) => {
    const svgString = decodeSvgData(base64Data);
    return (
      <div 
        className="w-full h-32 flex items-center justify-center bg-gray-50 rounded border"
        dangerouslySetInnerHTML={{ __html: svgString }}
      />
    );
  };

  return (
    <div className="space-y-8">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold tracking-tight">Shape Library</h1>
          <p className="text-muted-foreground">
            Manage SVG shapes for your experiments. Browse, import, and edit visual stimuli.
          </p>
        </div>
        <div className="flex space-x-2">
          <Dialog>
            <DialogTrigger asChild>
              <Button variant="outline">
                <Upload className="mr-2 h-4 w-4" />
                Import SVG
              </Button>
            </DialogTrigger>
            <DialogContent className="max-w-2xl">
              <DialogHeader>
                <DialogTitle>Import SVG Shape</DialogTitle>
                <DialogDescription>
                  Upload an SVG file or paste SVG XML content to add to your shape library.
                </DialogDescription>
              </DialogHeader>
              <div className="space-y-4">
                <div>
                  <label className="text-sm font-medium">Filename</label>
                  <Input placeholder="Enter shape name..." />
                </div>
                <div>
                  <label className="text-sm font-medium">SVG Content</label>
                  <Textarea 
                    placeholder="Paste SVG XML content here..."
                    className="min-h-[200px] font-mono text-sm"
                  />
                </div>
                <div className="flex justify-end space-x-2">
                  <Button variant="outline">Cancel</Button>
                  <Button>Import Shape</Button>
                </div>
              </div>
            </DialogContent>
          </Dialog>
          <Button>
            <Plus className="mr-2 h-4 w-4" />
            Create Shape
          </Button>
        </div>
      </div>

      {/* Summary Stats */}
      <div className="grid gap-6 md:grid-cols-4">
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium">Total Shapes</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">{mockShapeImages.length}</div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium">3D Shapes</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">
              {mockShapeImages.filter(s => s.filename.toLowerCase().includes('3d')).length}
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium">Geometric</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">
              {mockShapeImages.filter(s => 
                s.filename.toLowerCase().includes('cross') || 
                s.filename.toLowerCase().includes('position')
              ).length}
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm font-medium">Recently Added</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">
              {mockShapeImages.filter(s => {
                const createdAt = new Date(s.createdAt);
                const weekAgo = new Date();
                weekAgo.setDate(weekAgo.getDate() - 7);
                return createdAt > weekAgo;
              }).length}
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Search and Filter */}
      <Card>
        <CardHeader>
          <CardTitle>Browse Shapes</CardTitle>
          <CardDescription>
            Search and preview all available shapes in your library.
          </CardDescription>
        </CardHeader>
        <CardContent>
          <div className="flex items-center space-x-2 mb-6">
            <Search className="h-4 w-4 text-muted-foreground" />
            <Input
              placeholder="Search shapes by name..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              className="max-w-sm"
            />
          </div>

          <div className="grid gap-6 md:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4">
            {filteredShapes.map((shape) => (
              <Card key={shape.id} className="overflow-hidden">
                <CardContent className="p-4">
                  {/* SVG Preview */}
                  <div className="mb-4">
                    {renderSvg(shape.data)}
                  </div>

                  {/* Shape Info */}
                  <div className="space-y-2">
                    <div>
                      <h3 className="font-medium text-sm truncate">{shape.filename}</h3>
                      <p className="text-xs text-muted-foreground">
                        {shape.fileExtension} • Added {formatDate(shape.createdAt)}
                      </p>
                    </div>

                    {/* Tags based on filename */}
                    <div className="flex flex-wrap gap-1">
                      {shape.filename.toLowerCase().includes('3d') && (
                        <Badge variant="secondary" className="text-xs">3D</Badge>
                      )}
                      {shape.filename.toLowerCase().includes('volume') && (
                        <Badge variant="outline" className="text-xs">Volume</Badge>
                      )}
                      {shape.filename.toLowerCase().includes('position') && (
                        <Badge variant="outline" className="text-xs">Position</Badge>
                      )}
                      {shape.filename.toLowerCase().includes('cross') && (
                        <Badge variant="outline" className="text-xs">Geometric</Badge>
                      )}
                    </div>

                    {/* Actions */}
                    <div className="flex justify-between pt-2">
                      <Dialog>
                        <DialogTrigger asChild>
                          <Button variant="ghost" size="sm">
                            <Eye className="h-4 w-4" />
                          </Button>
                        </DialogTrigger>
                        <DialogContent className="max-w-2xl">
                          <DialogHeader>
                            <DialogTitle>{shape.filename}</DialogTitle>
                            <DialogDescription>
                              Preview and details for this shape.
                            </DialogDescription>
                          </DialogHeader>
                          <div className="space-y-4">
                            <div className="border rounded-lg p-4 bg-gray-50">
                              {renderSvg(shape.data)}
                            </div>
                            <div className="grid gap-2 text-sm">
                              <div><strong>Filename:</strong> {shape.filename}</div>
                              <div><strong>Type:</strong> {shape.fileExtension}</div>
                              <div><strong>Created:</strong> {formatDate(shape.createdAt)}</div>
                              <div><strong>Updated:</strong> {formatDate(shape.updatedAt)}</div>
                            </div>
                            <div>
                              <label className="text-sm font-medium">SVG Source</label>
                              <Textarea
                                value={decodeSvgData(shape.data)}
                                readOnly
                                className="mt-1 font-mono text-xs"
                                rows={8}
                              />
                            </div>
                          </div>
                        </DialogContent>
                      </Dialog>

                      <div className="flex space-x-1">
                        <Button variant="ghost" size="sm">
                          <Edit className="h-4 w-4" />
                        </Button>
                        <Button variant="ghost" size="sm">
                          <Trash2 className="h-4 w-4" />
                        </Button>
                      </div>
                    </div>
                  </div>
                </CardContent>
              </Card>
            ))}
          </div>

          {filteredShapes.length === 0 && (
            <div className="text-center py-12">
              <p className="text-muted-foreground">No shapes found matching your search.</p>
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
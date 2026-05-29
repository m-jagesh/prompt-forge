/**
 * SankeyDiagram Component
 * Visualizes user journey paths using Plotly.js Sankey diagram
 */
import type { SankeyDiagramData } from '@/lib/api/journeys';
import Plot from 'react-plotly.js';

interface SankeyDiagramProps {
  data: SankeyDiagramData;
}

/**
 * Converts SankeyDiagramData to Plotly.js Sankey format
 */
function convertToPlotlyFormat(data: SankeyDiagramData) {
  // Links already use node indices
  const source = data.links.map((link) => link.source);
  const target = data.links.map((link) => link.target);
  const value = data.links.map((link) => link.value);

  // Extract node labels
  const labels = data.nodes.map((node) => node.name);

  // Calculate node values (sum of incoming and outgoing links)
  const nodeValues = new Array(data.nodes.length).fill(0);
  data.links.forEach((link) => {
    nodeValues[link.source] += link.value;
    nodeValues[link.target] += link.value;
  });

  // Generate colors based on node type or use default palette
  const colors = data.nodes.map((node) => {
    // Color by page type
    if (node.name === '/') return 'rgba(31, 119, 180, 0.8)'; // Home - blue
    if (node.name.includes('/prompt/')) return 'rgba(255, 127, 14, 0.8)'; // Prompt detail - orange
    if (node.name.includes('/search')) return 'rgba(44, 160, 44, 0.8)'; // Search - green
    if (node.name.includes('/submit')) return 'rgba(214, 39, 40, 0.8)'; // Submit - red
    if (node.name.includes('/admin')) return 'rgba(148, 103, 189, 0.8)'; // Admin - purple
    if (node.name.includes('/profile')) return 'rgba(140, 86, 75, 0.8)'; // Profile - brown
    return 'rgba(127, 127, 127, 0.8)'; // Default - gray
  });

  return {
    type: 'sankey' as const,
    orientation: 'h' as const,
    node: {
      pad: 15,
      thickness: 20,
      line: {
        color: 'black',
        width: 0.5,
      },
      label: labels,
      color: colors,
      customdata: data.nodes.map((node, i) => ({
        name: node.name,
        value: nodeValues[i],
      })),
      hovertemplate: '<b>%{label}</b><br>Total visits: %{customdata.value}<extra></extra>',
    },
    link: {
      source,
      target,
      value,
      hovertemplate:
        '<b>%{source.label}</b> → <b>%{target.label}</b><br>Transitions: %{value}<extra></extra>',
      color: 'rgba(0, 0, 0, 0.2)',
    },
  };
}

export function SankeyDiagram({ data }: SankeyDiagramProps) {
  const plotData = convertToPlotlyFormat(data);

  return (
    <div className="w-full">
      <Plot
        data={[plotData as any]}
        layout={{
          title: {
            text: 'User Journey Flow',
            font: {
              size: 16,
              color: 'hsl(var(--foreground))',
            },
          },
          font: {
            size: 12,
            color: 'hsl(var(--muted-foreground))',
          },
          paper_bgcolor: 'transparent',
          plot_bgcolor: 'transparent',
          height: 600,
          margin: {
            l: 10,
            r: 10,
            t: 40,
            b: 10,
          },
        }}
        config={{
          responsive: true,
          displayModeBar: true,
          displaylogo: false,
          modeBarButtonsToRemove: ['lasso2d', 'select2d'],
        }}
        style={{ width: '100%', height: '600px' }}
        useResizeHandler={true}
      />
    </div>
  );
}

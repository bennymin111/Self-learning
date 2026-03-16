import type { CellType } from '../types';

export function Cell({ type }: { type: CellType }) {
  if (type === 'wall')  return <div className="cell wall" />;
  if (type === 'dot')   return <div className="cell"><div className="dot" /></div>;
  if (type === 'power') return <div className="cell"><div className="pellet" /></div>;
  return <div className="cell" />;
}

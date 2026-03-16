export type CellType = 'wall' | 'dot' | 'power' | 'empty';

export interface Position { row: number; col: number }

export type Direction = 'UP' | 'DOWN' | 'LEFT' | 'RIGHT';

export interface Ghost {
  id:         number;
  pos:        Position;
  dir:        Direction;
  color:      string;
  frightened: boolean;
}

export type GameStatus = 'idle' | 'playing' | 'paused' | 'dead' | 'won' | 'gameover';

export interface GameState {
  grid:          CellType[][];
  player:        Position;
  playerDir:     Direction;
  nextDir:       Direction;
  score:         number;
  highScore:     number;
  lives:         number;
  ghosts:        Ghost[];
  status:        GameStatus;
  frightenTimer: number;
  dotsLeft:      number;
}

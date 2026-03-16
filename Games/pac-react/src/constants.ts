export const TICK_MS        = 165;
export const POWER_DURATION = 28;
export const LIVES          = 3;
export const DOT_SCORE      = 10;
export const POWER_SCORE    = 50;
export const GHOST_SCORE    = 200;

// 17 columns × 13 rows
// # = wall  . = dot  o = power pellet  (space not used — every open cell has a dot)
export const MAP_ROWS = [
  '#################',
  '#.......#.......#',
  '#.##.##.#.##.##.#',
  '#o.............o#',
  '#.##.##.#.##.##.#',
  '#.......#.......#',
  '###.###.#.###.###',
  '#.......#.......#',
  '#.##.##.#.##.##.#',
  '#....#.....#....#',
  '#.##.##.#.##.##.#',
  '#.......#.......#',
  '#################',
];

export const ROWS = MAP_ROWS.length;        // 13
export const COLS = MAP_ROWS[0].length;     // 17

export const PLAYER_START = { row: 11, col: 8 };

export const GHOST_CONFIGS = [
  { id: 0, row: 1, col: 1,  color: '#ef4444' },   // Blinky – red    (top-left)
  { id: 1, row: 1, col: 15, color: '#f9a8d4' },   // Pinky  – pink   (top-right)
  { id: 2, row: 5, col: 1,  color: '#67e8f9' },   // Inky   – cyan   (mid-left)
  { id: 3, row: 5, col: 15, color: '#fb923c' },   // Clyde  – orange (mid-right)
];

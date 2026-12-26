/** Which Lantern Spirit. */
type Who = 'wick' | 'reed' | 'tallow' | 'glim';
type Move = 'idle' | 'run' | 'turn' | 'jump' | 'fall' | 'land' | 'dash' | 'attack' | 'upswing' | 'downhit' | 'gap' | 'swing' | 'throw' | 'heal' | 'hurt';
type Weapon = 'blade' | 'spear' | 'hammer';
/** x, y, width, height of the picture in art units: 100 to one unit in Unity, feet at 0,0, up is negative. */
type Box = [number, number, number, number];
interface Run { play(on: boolean): void; speed: number; playing: boolean }

declare namespace Lantern {
  /** One Lantern Spirit playing one move again and again. */
  function Spirit(host: Element, options: { who?: Who; move?: Move; weapon?: Weapon; box?: Box }): { set(change: object): void; run: Run };
  /** A fallen Lantern Spirit, floating. `revive` shows a friend reviving it, again and again. */
  function Ghost(host: Element, options: { who: Who; revive?: boolean }): Run;
  /** The Bell in one state, or doing one move. `order` says where it starts and ends, in units. */
  function Bell(host: Element, options: { move?: 'rest' | 'slam' | 'sweep' | 'toll' | 'snare' | 'shatter' | 'beaten'; order?: { from: number; to?: number; held?: boolean; fast?: boolean; gaps?: number[] }; broken?: boolean; open?: boolean; awake?: boolean; room?: boolean; box?: Box }): Run;
  /** The whole fight, playing by itself. */
  function Fight(host: Element, options?: { onPlay?(on: boolean): void }): { run: Run; goTo(seconds: number): void };
  /** Health (0 to 5) and Light (0 to 9) of one player. */
  function PlayerDisplay(host: Element, options: { who: Who; health: number; light: number; name?: string }): void;
  /** share runs from 0 to 1. */
  function BossBar(host: Element, options: { name: string; share: number }): void;
  /** Any drawing from Art, BellArt or World as a still picture. */
  function Picture(host: Element, box: Box, art: string): void;
  /** HTML of one line of help. */
  function prompt(key: string, words: string): string;
  /** HTML of one menu line. */
  function menuItem(words: string): string;
}

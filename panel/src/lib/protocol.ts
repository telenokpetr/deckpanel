// Типы сообщений протокола. Источник правды: protocol/PROTOCOL.md

export interface AgentInfo { name: string; version: string; port: number }
export interface ChannelInfo { id: string; name: string; kind: 'playback' | 'input' }

export interface TrackSlot { index: number; channel?: string | null; name: string; icon: string; color: string }
export interface ActionSlot { index: number; actionType?: string | null; name: string; icon: string; params: Record<string, string> }
export interface Page { id: string; name: string; tracks: TrackSlot[]; actions: ActionSlot[] }
export interface Profile { id: string; name: string; activePageId: string; pages: Page[] }

export interface WelcomeMsg { type: 'welcome'; agent: AgentInfo; paired: boolean; deviceId?: string }
export interface PairedMsg { type: 'paired'; token: string; deviceId: string }
export interface PongMsg { type: 'pong'; t: number }
export interface SnapshotMsg {
  type: 'snapshot'; agent: AgentInfo; profiles: Profile[]; channels: ChannelInfo[]
  activeProfileId: string; activePageId: string
}
export interface StateMsg { type: 'state'; activeProfileId: string; activePageId: string }
export interface ErrorMsg { type: 'error'; code: string; message: string; replyTo?: string }

export type ServerMsg = WelcomeMsg | PairedMsg | PongMsg | SnapshotMsg | StateMsg | ErrorMsg

export type ClientMsg =
  | { type: 'hello'; clientName: string; token?: string }
  | { type: 'pair'; pin: string; clientName: string }
  | { type: 'ping' }
  | { type: 'get_snapshot' }
  | { type: 'set_page'; pageId: string }
  | { type: 'set_profile'; profileId: string }

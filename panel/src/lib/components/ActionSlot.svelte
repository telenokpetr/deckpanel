<script lang="ts">
  import type { ActionSlot } from '../protocol'

  let { action }: { action: ActionSlot } = $props()
  const empty = $derived(!action.actionType)
</script>

<button class="slot" class:empty disabled={empty} title={action.actionType ?? ''}>
  {#if empty}
    <span class="muted">+</span>
  {:else}
    <span class="icon">{action.icon}</span>
    <span class="name">{action.name}</span>
  {/if}
</button>

<style>
  .slot {
    height: 72px; border-radius: 12px; display: flex; flex-direction: column; align-items: center; justify-content: center; gap: 4px;
    background: var(--panel); border: 1px solid var(--line); color: var(--fg);
  }
  .slot.empty { border-style: dashed; background: transparent; }
  .icon { font-size: 22px; }
  .name { font-size: 13px; }
</style>

<script lang="ts">
  import { onMount } from 'svelte'
  import { client } from './lib/client.svelte'
  import ConnectScreen from './lib/components/ConnectScreen.svelte'
  import PairScreen from './lib/components/PairScreen.svelte'
  import Deck from './lib/components/Deck.svelte'

  onMount(() => {
    client.connect()
    return () => client.disconnect()
  })
</script>

<main class="app">
  {#if client.status === 'online' && client.snapshot}
    <Deck />
  {:else if client.status === 'pairing'}
    <PairScreen />
  {:else}
    <ConnectScreen />
  {/if}
</main>

<style>
  .app {
    min-height: 100dvh;
    display: flex;
    flex-direction: column;
  }
</style>

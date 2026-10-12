<script lang="ts">
  import { client } from '../client.svelte'

  let pin = $state('')

  function submit(e: Event) {
    e.preventDefault()
    if (pin.length === 6) client.pair(pin)
  }

  function back() {
    client.disconnect()
    client.status = 'idle'
  }
</script>

<section class="screen">
  <h1>Сопряжение</h1>
  <p class="muted">Агент «{client.agentName}» на {client.host}</p>
  <p>Введите PIN из окна «Подключить планшет» на ПК.</p>

  <form onsubmit={submit}>
    <input
      class="pin"
      bind:value={pin}
      inputmode="numeric"
      pattern="[0-9]*"
      maxlength="6"
      placeholder="000000"
      autocomplete="one-time-code"
    />
    {#if client.pairError}<p class="error">{client.pairError}</p>{/if}
    <button type="submit" disabled={pin.length !== 6}>Сопрячь</button>
    <button type="button" class="ghost" onclick={back}>Другой адрес</button>
  </form>
</section>

<style>
  .screen { margin: auto; width: min(420px, 100%); padding: 24px 16px; display: flex; flex-direction: column; gap: 12px; }
  form { display: flex; flex-direction: column; gap: 12px; }
  .pin { font-size: 32px; letter-spacing: 0.4em; text-align: center; font-variant-numeric: tabular-nums; }
</style>

<template>
  <div>
    <button @click="fetchEvents">Reload</button>
    <div v-if="loading">Loading...</div>
    <ul v-else>
      <li v-for="event in events" :key="event.id">
        <h3>{{ event.title }}</h3>
        <p>{{ event.description }}</p>
        <small>{{ formatDate(event.eventDate) }} - {{ event.location }}</small>
      </li>
    </ul>
  </div>
</template>

<script setup>
import { ref } from 'vue'

const events = ref([])
const loading = ref(false)

function formatDate(dateString) {
  const d = new Date(dateString)
  return d.toLocaleString()
}

async function fetchEvents() {
  loading.value = true
  try {
    const res = await fetch('/api/event')
    if (!res.ok) throw new Error('Failed to fetch events')
    const data = await res.json()
    events.value = data
  } catch (err) {
    console.error(err)
    events.value = []
  } finally {
    loading.value = false
  }
}

fetchEvents()
</script>

<style scoped>
li {
  margin-bottom: 1rem;
}
</style>

<template>
  <div>
    <h2>Upcoming Events</h2>
    <div v-if="events.length === 0">No events found.</div>
    <div class="row">
      <div v-for="e in events" :key="e.id" class="card col" style="min-width:260px">
        <div style="display:flex;justify-content:space-between;align-items:center">
          <strong>{{ e.title }}</strong>
          <span class="small">{{ e.date }}</span>
        </div>
        <p class="small">{{ e.location }}</p>
        <p>{{ e.description }}</p>
        <div style="display:flex;gap:8px;justify-content:flex-end;margin-top:6px">
          <router-link :to="{ name: 'EventDetails', params: { id: e.id } }" class="btn btn-primary">Register</router-link>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import storage from '../services/storage'

export default {
  name: 'PublicEvents',
  data() {
    return { events: [] }
  },
  mounted() {
    this.events = storage.getEvents()
  }
}
</script>

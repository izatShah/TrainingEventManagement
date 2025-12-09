<template>
  <div class="card">
    <h2>Admin Panel</h2>
    <div v-if="!authenticated" class="small">
      <p>Please login at <router-link to="/admin/login">/admin/login</router-link></p>
    </div>

    <div v-else>
      <div style="display:flex;justify-content:space-between;align-items:center">
        <div>
          <button class="btn btn-ghost" @click="logout">Logout</button>
        </div>
        <div class="admin-tabs">
          <div :class="['tab', tab === 'events' ? 'active' : '']" @click="tab = 'events'">Events</div>
          <div :class="['tab', tab === 'registrations' ? 'active' : '']" @click="tab = 'registrations'">Registrations</div>
        </div>
      </div>

      <div v-if="tab === 'events'">
        <h3>Events</h3>
        <form @submit.prevent="saveEvent" class="card">
          <div class="row">
            <div class="col">
              <label>Title</label>
              <input v-model="eventForm.title" required />
            </div>
            <div class="col">
              <label>Date</label>
              <input type="date" v-model="eventForm.date" />
            </div>
          </div>

          <div>
            <label>Description</label>
            <input v-model="eventForm.description" />
          </div>
          <div class="row">
            <div class="col">
              <label>Location</label>
              <input v-model="eventForm.location" />
            </div>
            <div style="width:140px">
              <label>Capacity</label>
              <input type="number" v-model.number="eventForm.capacity" />
            </div>
          </div>
          <div style="display:flex;gap:8px;margin-top:8px">
            <button type="submit" class="btn btn-primary">Save</button>
            <button type="button" class="btn btn-ghost" @click="clearEventForm">Clear</button>
          </div>
        </form>

        <div style="margin-top:12px">
          <div v-for="e in events" :key="e.id" class="card" style="display:flex;justify-content:space-between;align-items:center">
            <div>
              <strong>{{ e.title }}</strong>
              <div class="small">{{ e.date }} — {{ e.location }}</div>
            </div>
            <div style="display:flex;gap:8px">
              <button class="btn btn-ghost" @click="editEvent(e)">Edit</button>
              <button class="btn btn-danger" @click="deleteEvent(e.id)">Delete</button>
            </div>
          </div>
        </div>
      </div>

      <div v-if="tab === 'registrations'">
        <h3>Registrations</h3>
        <div class="card row">
          <div style="flex:1">
            <label>Filter by event</label>
            <select v-model="selectedEventId">
              <option value="">All</option>
              <option v-for="e in events" :key="e.id" :value="e.id">{{ e.title }}</option>
            </select>
          </div>
          <div style="display:flex;align-items:center">
            <button class="btn btn-primary" @click="exportCSV">Export CSV</button>
          </div>
        </div>

        <div style="margin-top:10px">
          <div v-for="r in registrationsToShow" :key="r.id" class="card">
            <div style="display:flex;justify-content:space-between;align-items:center">
              <div>
                <strong>{{ r.name }}</strong> <div class="small">{{ r.email }} • {{ r.reference }}</div>
              </div>
              <div style="display:flex;gap:8px;align-items:center">
                <div class="small">Status: <span :class="['badge', r.status === 'approved' ? 'badge-success' : r.status === 'rejected' ? 'badge-reject' : 'badge-pending']">{{ r.status }}</span></div>
                <div>
                  <button v-if="r.status === 'pending'" class="btn btn-primary" @click="approve(r.id)">Approve</button>
                  <button v-if="r.status === 'pending'" class="btn btn-danger" @click="reject(r.id)">Reject</button>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import storage from '../services/storage'

export default {
  name: 'AdminPanel',
  data() {
    return {
      authenticated: false,
      tab: 'events',
      events: [],
      eventForm: { id: null, title: '', description: '', date: '', location: '', capacity: 0 },
      registrations: [],
      selectedEventId: ''
    }
  },
  computed: {
    registrationsToShow() {
      if (!this.selectedEventId) return this.registrations
      return this.registrations.filter(r => +r.eventId === +this.selectedEventId)
    }
  },
  mounted() {
    this.authenticated = storage.isAdminAuthenticated()
    this.loadEvents()
    this.loadRegistrations()
    if (!this.authenticated) {
      // if not authenticated, push to login
      this.$router.push('/admin/login')
    }
  },
  methods: {
    logout() {
      storage.adminLogout()
      this.authenticated = false
      this.$router.push('/')
    },
    loadEvents() {
      this.events = storage.getEvents()
    },
    saveEvent() {
      if (!this.eventForm.title) return
      if (this.eventForm.id) {
        storage.updateEvent(this.eventForm)
      } else {
        storage.createEvent(this.eventForm)
      }
      this.eventForm = { id: null, title: '', description: '', date: '', location: '', capacity: 0 }
      this.loadEvents()
    },
    editEvent(e) {
      this.eventForm = Object.assign({}, e)
    },
    clearEventForm() {
      this.eventForm = { id: null, title: '', description: '', date: '', location: '', capacity: 0 }
    },
    deleteEvent(id) {
      if (!confirm('Delete this event?')) return
      storage.deleteEvent(id)
      this.loadEvents()
      this.loadRegistrations()
    },
    loadRegistrations() {
      this.registrations = storage.getRegistrations()
    },
    approve(id) {
      storage.approveRegistration(id)
      this.loadRegistrations()
    },
    reject(id) {
      storage.rejectRegistration(id)
      this.loadRegistrations()
    },
    exportCSV() {
      const csv = storage.exportRegistrationsToCSV(this.selectedEventId || null)
      if (!csv) { alert('No registrations to export'); return }
      const blob = new Blob([csv], { type: 'text/csv' })
      const url = URL.createObjectURL(blob)
      const a = document.createElement('a')
      a.href = url
      a.download = "registrations.csv"
      a.click()
      URL.revokeObjectURL(url)
    }
  }
}
</script>

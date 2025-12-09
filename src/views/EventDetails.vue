<template>
  <div>
    <div v-if="!event" class="card">Event not found.</div>
    <div v-else class="card">
      <h2>{{ event.title }}</h2>
      <p><strong>Date:</strong> {{ event.date }} | <strong>Location:</strong> {{ event.location }}</p>
      <p>{{ event.description }}</p>

      <h3>Register for this event</h3>
      <form @submit.prevent="submit">
        <div>
          <label>Name</label>
          <input v-model="form.name" required />
        </div>
        <div>
          <label>Email</label>
          <input v-model="form.email" type="email" required />
        </div>
        <div>
          <label>Phone</label>
          <input v-model="form.phone" />
        </div>
        <div style="display:flex;gap:8px;justify-content:flex-start;margin-top:6px">
          <button type="submit" class="btn btn-primary">Register</button>
          <router-link class="btn btn-ghost" to="/">Back to events</router-link>
        </div>
      </form>

      <div v-if="registered" style="margin-top:10px" class="card">
        <h4>Registration submitted</h4>
        <p>Reference: <code>{{ registered.reference }}</code></p>
        <p>Status: <span :class="['badge', registered.status === 'approved' ? 'badge-success' : registered.status === 'rejected' ? 'badge-reject' : 'badge-pending']">{{ registered.status }}</span></p>
        <p>We have sent a confirmation email (simulated).</p>
      </div>
    </div>
  </div>
</template>

<script>
import storage from '../services/storage'

export default {
  name: 'EventDetails',
  props: ['id'],
  data() {
    return {
      event: null,
      form: { name: '', email: '', phone: '' },
      registered: null
    }
  },
  mounted() {
    const eventId = this.$route.params.id || this.id
    this.event = storage.getEvent(eventId)
  },
  methods: {
    submit() {
      if (!this.event) return
      const reg = storage.createRegistration({
        eventId: this.event.id,
        name: this.form.name,
        email: this.form.email,
        phone: this.form.phone
      })
      this.registered = reg
      // Clear form
      this.form = { name: '', email: '', phone: '' }
    }
  }
}
</script>

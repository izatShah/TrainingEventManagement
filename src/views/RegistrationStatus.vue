<template>
  <div class="card">
    <h2>Check Registration Status</h2>
    <form @submit.prevent="lookup">
      <div>
        <label>Reference number</label>
        <input v-model="reference" placeholder="REG-...?" />
      </div>
      <div class="small">or</div>
      <div>
        <label>Email</label>
        <input v-model="email" type="email" placeholder="your@example.com" />
      </div>
      <div>
        <button type="submit" class="btn btn-primary">Find</button>
      </div>
    </form>

    <div v-if="results && results.length === 0" class="small">No registrations found.</div>
    <div v-if="results && results.length > 0" style="margin-top:10px">
      <div v-for="r in results" :key="r.id" class="card">
        <div style="display:flex;justify-content:space-between"><strong>{{ r.name }}</strong><span class="small">{{ r.reference }}</span></div>
        <div class="small">Event: {{ r.eventTitle }}</div>
        <div style="margin-top:6px">Status: <span :class="['badge', r.status === 'approved' ? 'badge-success' : r.status === 'rejected' ? 'badge-reject' : 'badge-pending']">{{ r.status }}</span></div>
      </div>
    </div>
  </div>
</template>

<script>
import storage from '../services/storage'

export default {
  name: 'RegistrationStatus',
  data() {
    return { reference: '', email: '', results: null }
  },
  methods: {
    lookup() {
      let regs = []
      if (this.reference) {
        regs = storage.getRegistrations({ reference: this.reference })
      } else if (this.email) {
        regs = storage.getRegistrations({ email: this.email })
      }
      // enrich with eventTitle
      this.results = regs.map(r => Object.assign({}, r, { eventTitle: storage.getEvent(r.eventId)?.title || r.eventId }))
    }
  }
}
</script>

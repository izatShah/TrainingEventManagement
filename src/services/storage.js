// Simple localStorage-backed mock API for events and registrations

const STORAGE_KEYS = {
  EVENTS: 'training_events',
  REGISTRATIONS: 'training_registrations',
  ADMIN_SESSION: 'training_admin_session'
}

function read(key) {
  const raw = localStorage.getItem(key)
  return raw ? JSON.parse(raw) : []
}

function write(key, data) {
  localStorage.setItem(key, JSON.stringify(data))
}

function seed() {
  if (!localStorage.getItem(STORAGE_KEYS.EVENTS)) {
    const events = [
      {
        id: 1,
        title: 'Vue Basics Workshop',
        description: 'Intro to Vue 3 basics',
        date: '2025-12-10',
        location: 'Online',
        capacity: 50
      },
      {
        id: 2,
        title: 'Advanced Vue Patterns',
        description: 'Deep dive into patterns',
        date: '2025-12-15',
        location: 'Conference Room A',
        capacity: 30
      }
    ]
    write(STORAGE_KEYS.EVENTS, events)
  }
  if (!localStorage.getItem(STORAGE_KEYS.REGISTRATIONS)) {
    write(STORAGE_KEYS.REGISTRATIONS, [])
  }
}

function nextId(items) {
  if (!items || items.length === 0) return 1
  return Math.max(...items.map(i => i.id)) + 1
}

// Event API
export function getEvents() {
  seed()
  return read(STORAGE_KEYS.EVENTS)
}

export function getEvent(id) {
  seed()
  const events = read(STORAGE_KEYS.EVENTS)
  return events.find(e => +e.id === +id)
}

export function createEvent(e) {
  const events = read(STORAGE_KEYS.EVENTS)
  e.id = nextId(events)
  events.push(e)
  write(STORAGE_KEYS.EVENTS, events)
  return e
}

export function updateEvent(updated) {
  const events = read(STORAGE_KEYS.EVENTS)
  const idx = events.findIndex(e => +e.id === +updated.id)
  if (idx >= 0) {
    events[idx] = updated
    write(STORAGE_KEYS.EVENTS, events)
    return updated
  }
  return null
}

export function deleteEvent(id) {
  let events = read(STORAGE_KEYS.EVENTS)
  events = events.filter(e => +e.id !== +id)
  write(STORAGE_KEYS.EVENTS, events)
}

// Registration API
export function createRegistration(reg) {
  const regs = read(STORAGE_KEYS.REGISTRATIONS)
  const id = nextId(regs)
  const reference = 'REG-' + Date.now().toString(36)
  const created = {
    id,
    eventId: +reg.eventId,
    name: reg.name,
    email: reg.email,
    phone: reg.phone || '',
    status: 'pending',
    reference,
    createdAt: new Date().toISOString()
  }
  regs.push(created)
  write(STORAGE_KEYS.REGISTRATIONS, regs)
  return created
}

export function getRegistrations(opts = {}) {
  const regs = read(STORAGE_KEYS.REGISTRATIONS)
  if (opts.eventId) return regs.filter(r => +r.eventId === +opts.eventId)
  if (opts.reference) return regs.filter(r => r.reference === opts.reference)
  if (opts.email) return regs.filter(r => r.email.toLowerCase() === opts.email.toLowerCase())
  return regs
}

export function getRegistration(id) {
  const regs = read(STORAGE_KEYS.REGISTRATIONS)
  return regs.find(r => +r.id === +id)
}

export function updateRegistration(reg) {
  const regs = read(STORAGE_KEYS.REGISTRATIONS)
  const idx = regs.findIndex(r => +r.id === +reg.id)
  if (idx >= 0) {
    regs[idx] = reg
    write(STORAGE_KEYS.REGISTRATIONS, regs)
    return reg
  }
  return null
}

export function approveRegistration(id) {
  const reg = getRegistration(id)
  if (!reg) return null
  reg.status = 'approved'
  return updateRegistration(reg)
}

export function rejectRegistration(id) {
  const reg = getRegistration(id)
  if (!reg) return null
  reg.status = 'rejected'
  return updateRegistration(reg)
}

// Admin session (very basic)
export function adminLogin({ username, password }) {
  // hardcoded admin: admin / password
  if (username === 'admin' && password === 'password') {
    const token = 'token-' + Date.now()
    write(STORAGE_KEYS.ADMIN_SESSION, { token, username })
    return { token, username }
  }
  return null
}

export function adminLogout() {
  localStorage.removeItem(STORAGE_KEYS.ADMIN_SESSION)
}

export function isAdminAuthenticated() {
  return !!localStorage.getItem(STORAGE_KEYS.ADMIN_SESSION)
}

// Export registrations to CSV
export function exportRegistrationsToCSV(eventId) {
  const regs = getRegistrations({ eventId })
  if (!regs || regs.length === 0) return null
  const columns = ['id', 'reference', 'name', 'email', 'phone', 'status', 'createdAt']
  const csv = [columns.join(',')]
  regs.forEach(r => {
    csv.push(columns.map(c => JSON.stringify(r[c] ?? '')).join(','))
  })
  return csv.join('\n')
}

// Ensure seed called at load
seed()

export default {
  getEvents,
  getEvent,
  createEvent,
  updateEvent,
  deleteEvent,
  createRegistration,
  getRegistrations,
  getRegistration,
  updateRegistration,
  approveRegistration,
  rejectRegistration,
  adminLogin,
  adminLogout,
  isAdminAuthenticated,
  exportRegistrationsToCSV
}

<template>
  <div class="card" style="max-width:420px;margin:20px auto">
    <h2>Admin Login</h2>
    <form @submit.prevent="login">
      <div>
        <label>Username</label>
        <input v-model="username" required />
      </div>
      <div>
        <label>Password</label>
        <input v-model="password" type="password" required />
      </div>
      <div>
        <button class="btn btn-primary">Login</button>
      </div>
    </form>
    <div v-if="error" class="small" style="margin-top:8px">{{ error }}</div>
  </div>
</template>

<script>
import storage from '../services/storage'

export default {
  name: 'AdminLogin',
  data() {
    return { username: '', password: '', error: null }
  },
  methods: {
    login() {
      const result = storage.adminLogin({ username: this.username, password: this.password })
      if (result) {
        this.$router.push('/admin')
      } else {
        this.error = 'Invalid credentials. Use admin / password'
      }
    }
  }
}
</script>

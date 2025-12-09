<template>
  <div id="app">
    <div class="app-overlay">
      <div class="container">
        <header>
          <h1>Training Event Management</h1>
          <nav>
            <router-link to="/">Events</router-link>
            <router-link to="/status">Check Registration</router-link>
            <router-link to="/admin/login">Admin</router-link>
          </nav>
        </header>
        <main>
          <router-view />
        </main>
        <footer>
          &copy; 2025 Training Event Management · Demo app
        </footer>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'App'
}
</script>

<style>
#app {
  font-family: Avenir, Helvetica, Arial, sans-serif;
  -webkit-font-smoothing: antialiased;
  -moz-osx-font-smoothing: grayscale;
  text-align: center;
  color: #2c3e50;
  margin-top: 60px;
}

header {
  display:flex;
  align-items:center;
  justify-content:space-between;
  padding: 10px 20px;
  background:#f5f5f5;
  border-bottom:1px solid #ddd;
}
header h1 { margin:0 }
nav a { margin-left: 15px }
main { padding: 20px }
</style>

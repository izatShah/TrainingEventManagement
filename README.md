# Training Event Management (trainingeventfrontend)

This is a simple demo frontend app for Training Event Management. It provides:

- Admin role (login at `/admin/login`): CRUD events, view/export registrations, approve/reject registrations
- Public user: browse events, register for events, check registration status by email or reference number

Note: This is a simple demo that uses localStorage as a mock backend; no server is required.

## Project setup
```
npm install
```
Install dependencies:

```powershell
npm install
```

Run dev server:

```powershell
npm run serve
```

Default admin credentials: `admin` / `password`

The app stores events and registrations in the browser's Local Storage. To reset, clear localStorage for this site or open devtools and clear for domain.

### Compiles and hot-reloads for development
```
npm run serve
```

### Compiles and minifies for production
```
npm run build
```

### Lints and fixes files
```
npm run lint
```

### Customize configuration
See [Configuration Reference](https://cli.vuejs.org/config/).

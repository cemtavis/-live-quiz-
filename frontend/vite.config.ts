import { networkInterfaces } from 'node:os'
import { defineConfig, loadEnv } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

function getLanAddress() {
  const interfaces = Object.entries(networkInterfaces())
    .filter(([name]) => !/(virtual|vEthernet|wsl|docker|vmware|virtualbox|loopback)/i.test(name))
    .sort(([first], [second]) => {
      const priority = (name: string) => (/wi-?fi|wireless/i.test(name) ? 0 : /ethernet|lan/i.test(name) ? 1 : 2)
      return priority(first) - priority(second)
    })

  for (const [, addresses] of interfaces) {
    for (const address of addresses ?? []) {
      if (address.family !== 'IPv4' || address.internal) continue
      if (
        address.address.startsWith('10.') ||
        address.address.startsWith('192.168.') ||
        /^172\.(1[6-9]|2\d|3[01])\./.test(address.address)
      ) {
        return address.address
      }
    }
  }
  return 'localhost'
}

// https://vite.dev/config/
export default defineConfig(({ command, mode }) => {
  const env = loadEnv(mode, process.cwd(), 'VITE_')
  const joinOrigin = env.VITE_JOIN_ORIGIN || (command === 'serve' ? `http://${getLanAddress()}:5173` : '')

  return {
    plugins: [react(), tailwindcss()],
    define: {
      'import.meta.env.VITE_JOIN_ORIGIN': JSON.stringify(joinOrigin),
    },
    server: {
      host: true,
      port: 5173,
      strictPort: true,
      proxy: {
        '/api': 'http://localhost:5249',
      },
    },
  }
})

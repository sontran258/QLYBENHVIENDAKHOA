import { chromium } from 'playwright'
import { readFileSync } from 'node:fs'
import { join } from 'node:path'
import { tmpdir } from 'node:os'
let root = process.argv.includes('--live-server') ? 'http://127.0.0.1:5500/' : 'http://localhost:5173/'
if (process.argv.includes('--live-server') && (await (await fetch(root)).text()).includes('/src/main.jsx')) {
  root += 'dist/'
}
console.log('Kiểm tra giao diện tại', root)
const values = JSON.parse(
  readFileSync(
    new URL('../../Postman/Hospital.local.postman_environment.json', import.meta.url),
    'utf8'
  ).replace(/^\uFEFF/, '')
).values
const browser = await chromium.launch({ channel: 'chrome', headless: true })
try {
  const errors = []
  for (const name of ['admin', 'bacsi', 'yta', 'dieuduong', 'ketoan', 'benhnhan']) {
    const p = await browser.newPage({ viewport: { width: 1366, height: 820 }, locale: 'vi-VN' })
    p.setDefaultTimeout(12000)
    p.on('pageerror', (e) => errors.push(e.message))
    p.on('response', (r) => {
      if (r.status() >= 400) errors.push(r.status() + ' ' + r.url().split('?')[0])
    })
    await p.goto(root)
    await p.locator('[name=username]').waitFor()
    if (name === 'admin') {
      await p.evaluate(() => document.fonts.ready)
      if (process.env.CAPTURE_DEMO)
        await p.screenshot({ path: join(tmpdir(), 'ankhang-login.png') })
    }
    await p.fill('[name=username]', name)
    await p.fill('[name=password]', values.find((v) => v.key === name + 'Password').value)
    await p.click('form button.primary')
    await p.waitForSelector('.metrics')
    if (process.env.CAPTURE_DEMO && name === 'admin')
      await p.screenshot({ path: join(tmpdir(), 'ankhang-dashboard.png') })
    const links = await p.locator('nav a').evaluateAll((a) => a.map((x) => x.href))
    for (const link of links) {
      await p.goto(link)
      await p.waitForLoadState('networkidle')
      await p.locator('.spin').first().waitFor({ state: 'hidden' })
      if (!(await p.locator('main h1').count())) errors.push('Blank ' + link)
      if (await p.locator('.error').count()) errors.push('API ' + link)
      if (link.endsWith('/beds') && name === 'admin') {
        await p.getByRole('button', { name: 'Thêm giường bệnh' }).click()
        await p.locator('dialog [name=wardId]').waitFor()
        await p.keyboard.press('Escape')
      }
    }
    if (name === 'admin') {
      await p.setViewportSize({ width: 390, height: 844 })
      await p.goto(root + '#/home')
      await p.waitForSelector('.metrics')
      await p.waitForTimeout(350)
      if (process.env.CAPTURE_DEMO)
        await p.screenshot({ path: join(tmpdir(), 'ankhang-mobile.png') })
    }
    console.log(name, links.length, 'trang', errors)
    await p.close()
  }
  if (errors.length) process.exitCode = 1
} finally {
  await browser.close()
}

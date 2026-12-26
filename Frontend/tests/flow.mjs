import { chromium } from 'playwright'
import { readFileSync } from 'node:fs'
import { randomUUID } from 'node:crypto'
import assert from 'node:assert/strict'
if (process.argv[2] !== '--demo') throw Error('Chỉ chạy trên CSDL mẫu với --demo')
const values = JSON.parse(
  readFileSync(
    new URL('../../Postman/Hospital.local.postman_environment.json', import.meta.url),
    'utf8'
  ).replace(/^\uFEFF/, '')
).values
const browser = await chromium.launch({ channel: 'chrome', headless: true })
const p = await browser.newPage({ viewport: { width: 1366, height: 820 }, locale: 'vi-VN' })
p.setDefaultTimeout(8000)
p.on('pageerror', (e) => console.error(e.message))
p.on('response', (r) => {
  if (r.status() >= 400) console.log(r.status(), r.url().split('?')[0])
})
const button = (name, el = p) => el.getByRole('button', { name, exact: true }).click()
const nav = (page) => p.locator('nav [href="#/' + page + '"]').click()
const input = (name) => p.locator('dialog [name="' + name + '"]')
async function enter(fields) {
  for (const [key, value] of Object.entries(fields)) await input(key).fill(value)
}
async function save() {
  await p.click('dialog .dialogFoot button:last-child')
  await p.locator('dialog').waitFor({ state: 'hidden' })
  await p.waitForLoadState('networkidle')
}
async function login(name) {
  if (await p.locator('.logout').count()) await p.click('.logout')
  await p.fill('input[name=username]', name)
  await p.fill('input[name=password]', values.find((x) => x.key === name + 'Password').value)
  await p.click('form .primary')
  await p.waitForSelector('.metrics')
}
const uid = Date.now().toString(),
  name = 'Ca thử giao diện ' + uid
const row = () => p.locator('tbody tr').filter({ hasText: name })
try {
  await p.goto('http://localhost:5173')
  await login('admin')
  await nav('patients')
  await button('Đăng ký bệnh nhân')
  await enter({
    fullName: name,
    birthDate: '1996-05-20',
    insuranceNumber: 'UI' + uid,
    coveragePercent: '80',
    username: 'ui' + uid,
    password: randomUUID(),
  })
  await input('gender').selectOption('Nam')
  await save()
  console.log('Đã đăng ký', uid)
  await button('Nhập viện', row())
  await input('departmentId').selectOption('1')
  await input('doctorId').selectOption(values.find((x) => x.key === 'doctorId').value)
  await input('wardId').selectOption('1')
  await input('bedId').selectOption({ index: 1 })
  await save()
  console.log('Đã nhập viện')
  await login('bacsi')
  await nav('admissions')
  await button('Hồ sơ', row())
  await button('Lập bệnh án')
  await enter({
    symptoms: 'Mô phỏng',
    diagnosis: 'Dữ liệu mẫu',
    treatmentPlan: 'Theo dõi mẫu',
    summary: 'Hoàn tất thử nghiệm',
    changeReason: 'Tạo hồ sơ mẫu',
  })
  await save()
  console.log('Đã lập bệnh án')
  await button('Điều trị')
  await button('Thêm lần điều trị')
  await enter({ description: 'Chăm sóc mẫu', cost: '100000' })
  await input('covered').check()
  await save()
  await button('Xét nghiệm')
  await button('Thêm kết quả xét nghiệm')
  await enter({ testName: 'Kiểm thử', result: 'Mẫu', cost: '50000' })
  await save()
  await button('Lịch phẫu thuật')
  await button('Đặt lịch')
  await enter({ name: 'Thử lịch ' + uid, room: 'UI' + uid, cost: '200000' })
  await save()
  await p.locator('tr').filter({ hasText: uid }).getByTitle('Hủy lịch').click()
  await save()
  console.log('Đã ghi điều trị, xét nghiệm, đặt và hủy lịch')
  await button('Tạm tính')
  assert.match(await p.locator('.balance').innerText(), /120.000/)
  await button('Ra viện')
  await save()
  console.log('Đã ra viện')
  await login('ketoan')
  await nav('invoices')
  assert.match(await row().innerText(), /120.000/)
  await button('Thu tiền', row())
  await save()
  assert.match(await row().innerText(), /Đã thu/)
  console.log('Đã thu 120.000 đồng và đối chiếu BHYT')
} catch (e) {
  console.log('Vị trí', p.url(), await p.locator('.error').allTextContents())
  throw e
} finally {
  await browser.close()
}

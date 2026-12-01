// Verifies custom controller communication on the bundled dist/js/velle.js runtime.
import { tick, mount } from "./setup.js"
import { test } from "node:test"
import assert from "node:assert/strict"
import { define, controller, controllerFor } from "../../dist/js/velle.js"

const markup = `<div data-counter>
  <output data-counter-target="output"></output>
  <button data-counter-action="increment">Add to cart</button>
</div>

<nav data-cart data-cart-count="0" data-cart-action="velle:counter:change@window->refresh">
  <span class="badge" data-cart-target="badge"></span>
  <span data-cart-target="total"></span>
</nav>`

const requests = []
globalThis.fetch = async (url, { signal }) => {
  requests.push({ url, signal })
  return { text: async () => "$12" }
}

define("counter", class extends controller({
  targets: { output: HTMLElement },
  values: { count: 0 },
}) {
  connect() {
    this.countChanged()
  }

  increment() {
    this.count++
  }

  countChanged() {
    const { output } = this.$
    if (output) output.textContent = String(this.count)
    this.dispatch("change", { count: this.count })
  }
})

define("cart", class extends controller({
  targets: { badge: HTMLElement, total: HTMLElement },
  values: { count: 0, url: "/cart/total" },
}) {
  connect() {
    this.on(document, "visibilitychange", () => this.#loadTotal())
    this.countChanged()
  }

  /** @param {CustomEvent<{ count: number }>} event */
  refresh(event) {
    this.count = event.detail.count
  }

  countChanged() {
    const { badge } = this.$
    if (badge) badge.textContent = String(this.count)
    this.#loadTotal()
  }

  async #loadTotal() {
    try {
      const response = await fetch(this.url, { signal: this.signal })
      const { total } = this.$
      if (total) total.textContent = await response.text()
    } catch (error) {
      if (!this.signal.aborted) throw error
    }
  }
})

test("the cart follows the counter through its event", async () => {
  const wrapper = await mount(`<div>${markup}</div>`)
  const cart = wrapper.querySelector("[data-cart]")
  await tick()

  wrapper.querySelector("button").click()
  await tick()
  await tick()

  assert.equal(wrapper.querySelector("output").textContent, "1")
  assert.equal(cart.getAttribute("data-cart-count"), "1")
  assert.equal(cart.querySelector("[data-cart-target=badge]").textContent, "1")
  assert.equal(cart.querySelector("[data-cart-target=total]").textContent, "$12")
  assert.equal(controllerFor(cart, "cart").count, 1)

  const { signal, url } = requests.at(-1)
  assert.equal(url, "/cart/total")
  assert.equal(signal.aborted, false)

  wrapper.remove()
  await tick()
  assert.equal(signal.aborted, true)
})

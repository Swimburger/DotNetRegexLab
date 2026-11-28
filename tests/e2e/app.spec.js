import { expect, test } from "@playwright/test";

test("runs the real .NET regex and exposes groups and captures", async ({ page }) => {
  await page.goto("/");
  const run = page.getByRole("button", { name: "Run regex" });
  await expect(run).toBeVisible({ timeout: 60_000 });
  await expect(page.getByRole("heading", { name: "Test a regex" })).toBeVisible();
  await expect(page.getByText(".NET Regex Tester", { exact: true })).toHaveCount(1);
  await run.click();

  await expect(page.getByRole("heading", { name: "Results" })).toBeFocused();
  await expect(page.locator(".result-summary")).toContainText("2 matches");
  await expect(page.getByRole("table", { name: "Groups and captures for match 1" })).toBeVisible();
  await expect(page.getByRole("columnheader", { name: "Capture history" }).first()).toBeVisible();

  await page.getByLabel("Curated example").selectOption("capture-history");
  await run.click();
  const firstMatchTable = page.getByRole("table", { name: "Groups and captures for match 1" });
  await expect(firstMatchTable).toContainText("red");
  await expect(firstMatchTable).toContainText("green");
  await expect(firstMatchTable).toContainText("blue");
  await page.getByText("C# for this regex", { exact: true }).click();
  await expect(page.getByText("GeneratedRegex", { exact: false }).first()).toBeVisible();
});

test("previews .NET replacement syntax", async ({ page }) => {
  await page.goto("/");
  await expect(page.getByRole("button", { name: "Run regex" })).toBeVisible({ timeout: 60_000 });
  await page.getByLabel("Curated example").selectOption("named-replacement");
  await expect(page.getByLabel("Replacement pattern")).toHaveValue("${first} ${last}");
  await page.getByRole("button", { name: "Run regex" }).click();
  await expect(page.getByRole("heading", { name: "Replacement output" })).toBeVisible();
  await expect(page.locator(".output-card pre")).toContainText("Ada Lovelace");
  await expect(page.locator(".output-card pre")).toContainText("Grace Hopper");
});

test("reports invalid patterns only after evaluation and clears the error while editing", async ({ page }) => {
  await page.goto("/");
  const pattern = page.getByRole("textbox", { name: "Pattern", exact: true });
  await expect(pattern).toBeVisible({ timeout: 60_000 });
  await pattern.fill("(");
  await expect(page.locator("#pattern-error")).toHaveCount(0);
  await page.getByRole("button", { name: "Run regex" }).click();
  await expect(pattern).toHaveAttribute("aria-invalid", "true");
  await expect(page.locator("#pattern-error")).toBeVisible();
  await pattern.fill("\\w+");
  await expect(pattern).toHaveAttribute("aria-invalid", "false");
  await expect(page.locator("#pattern-error")).toHaveCount(0);
});

test("inserts quick-reference tokens and remains usable on a narrow viewport", async ({ page }) => {
  await page.setViewportSize({ width: 375, height: 812 });
  await page.goto("/");
  await expect(page.getByRole("button", { name: "Run regex" })).toBeVisible({ timeout: 60_000 });
  const pattern = page.getByRole("textbox", { name: "Pattern", exact: true });
  await pattern.fill("");
  await page.getByText(".NET regex quick reference", { exact: true }).click();
  await page.getByRole("button", { name: /Insert Any Unicode letter/ }).click();
  await expect(pattern).toHaveValue("\\p{L}");
  await expect(page.getByRole("table", { name: "Pattern tokens" })).toBeVisible();
  expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBeLessThanOrEqual(375);
  expect(await page.locator('meta[name="viewport"]').getAttribute("content")).not.toMatch(/maximum-scale|user-scalable/i);
  const minimumHeight = await page.getByRole("button", { name: "Run regex" }).evaluate((button) => button.getBoundingClientRect().height);
  expect(minimumHeight).toBeGreaterThanOrEqual(44);
});

test("serves security headers, SPA fallback, and framework assets", async ({ page, request }) => {
  const root = await request.get("/");
  expect(root.status()).toBe(200);
  expect(root.headers()["x-content-type-options"]).toBe("nosniff");
  expect(root.headers()["referrer-policy"]).toBe("strict-origin-when-cross-origin");
  expect(root.headers()["content-security-policy"]).toContain("frame-ancestors 'none'");

  const deepLink = await request.get("/docs/example", { headers: { Accept: "text/html" } });
  expect(deepLink.status()).toBe(200);

  await page.goto("/");
  await expect(page.getByRole("button", { name: "Run regex" })).toBeVisible({ timeout: 60_000 });
  const frameworkUrl = await page.evaluate(() => performance.getEntriesByType("resource")
    .map((entry) => entry.name)
    .find((url) => /\/_framework\/.*\.(wasm|dll)$/.test(url)));
  expect(frameworkUrl).toBeTruthy();
  const framework = await request.get(frameworkUrl);
  expect(framework.status()).toBe(200);
  expect(framework.headers()["cache-control"]).toContain("immutable");
  expect(framework.headers()["content-type"]).toMatch(/application\/(wasm|octet-stream)/);
});

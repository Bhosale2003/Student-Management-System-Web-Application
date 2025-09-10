using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using StudentApp.Models;

namespace StudentApp.Controllers
{
    public class RegestrationsController : Controller
    {
        private OptionEntities db = new OptionEntities();

        // GET: Regestrations
        public ActionResult Index()
        {
            var regestrations = db.Regestrations.Include(r => r.batch).Include(r => r.Course);
            return View(regestrations.ToList());
        }

        // GET: Regestrations/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Regestration regestration = db.Regestrations.Find(id);
            if (regestration == null)
            {
                return HttpNotFound();
            }
            return View(regestration);
        }

        // GET: Regestrations/Create
        public ActionResult Create()
        {
            ViewBag.batch_id = new SelectList(db.batches, "id", "batch1");
            ViewBag.course_id = new SelectList(db.Courses, "id", "course1");
            return View();
        }

        // POST: Regestrations/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "id,first_name,last_name,nic,course_id,batch_id,telno")] Regestration regestration)
        {
            if (ModelState.IsValid)
            {
                db.Regestrations.Add(regestration);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.batch_id = new SelectList(db.batches, "id", "batch1", regestration.batch_id);
            ViewBag.course_id = new SelectList(db.Courses, "id", "course1", regestration.course_id);
            return View(regestration);
        }

        // GET: Regestrations/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Regestration regestration = db.Regestrations.Find(id);
            if (regestration == null)
            {
                return HttpNotFound();
            }
            ViewBag.batch_id = new SelectList(db.batches, "id", "batch1", regestration.batch_id);
            ViewBag.course_id = new SelectList(db.Courses, "id", "course1", regestration.course_id);
            return View(regestration);
        }

        // POST: Regestrations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "id,first_name,last_name,nic,course_id,batch_id,telno")] Regestration regestration)
        {
            if (ModelState.IsValid)
            {
                db.Entry(regestration).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.batch_id = new SelectList(db.batches, "id", "batch1", regestration.batch_id);
            ViewBag.course_id = new SelectList(db.Courses, "id", "course1", regestration.course_id);
            return View(regestration);
        }

        // GET: Regestrations/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Regestration regestration = db.Regestrations.Find(id);
            if (regestration == null)
            {
                return HttpNotFound();
            }
            return View(regestration);
        }

        // POST: Regestrations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Regestration regestration = db.Regestrations.Find(id);
            db.Regestrations.Remove(regestration);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

from flask import Flask, render_template, url_for, request, redirect, session, flash, jsonify
from datetime import datetime, timedelta
from flask_bcrypt import Bcrypt
from src_noSQL.login import *
from src_noSQL.hotel import *
from src_noSQL.bookingManagement import *
from src_noSQL.processpayment import *
import ast
import sys
import logging
from flask_pymongo import PyMongo
from bson.objectid import ObjectId
import datetime

import math
from collections import Counter


app = Flask(__name__, static_url_path='/static/')

app.secret_key = "ad!!asd02938192HH#!0984n"
app.permanent_session_lifetime = timedelta(minutes=5)

app.config["MONGO_URI"] = "mongodb+srv://Ray:raynoldtan@2103project.0au04.mongodb.net/2103?retryWrites=true&w=majority"

mongo = PyMongo(app)
bcrypt = Bcrypt(app)
cartItems = []


@app.route('/', methods=['GET', 'POST'])
def index():
    if not session.get('cart'):
        session['cart'] = []
    hotelData = retrieveTop5HighestRatingHotels(mongo)
    if "user" in session:
        user = session["user"]
        return render_template('index.html', usr=user, hotelData=hotelData)
    else:
        return render_template('index.html', hotelData=hotelData)


@app.route('/login', methods=['GET', 'POST'])
def login():
    if request.method == "POST" and 'Email' in request.form and 'password' in request.form:
        session.permanent = True
        user = request.form["Email"]
        password = request.form["password"]
        if (validateUser(mongo, bcrypt, user, password)):
            moveToHistory(mongo, session['user_id'])
            return redirect(url_for("homepage"))
        else:
            flash("Username or Password is invalid", "info")
            return render_template('login.html')

    else:
        if "user" in session:
            return redirect(url_for("homepage"))
        return render_template('login.html')


@app.route('/register', methods=['GET', 'POST'])
def register():
    if request.method == "POST" and 'Email' in request.form and 'password' in request.form:
        user = request.form["Email"]
        password = request.form["password"]
        hashed_pw = bcrypt.generate_password_hash(password).decode('utf-8')

        userData = (user, hashed_pw)

        firstName = request.form["fname"]
        lastName = request.form["lname"]
        dateOfBirth = request.form["DOB"]
        userContact = request.form["contact"]
        address = request.form["address"]
        postal = request.form["postal"]

        profileData = (firstName, lastName, dateOfBirth,
                       address, postal, userContact)

        if (registerUser(mongo, userData, profileData)):
            return redirect(url_for("login"))
        else:
            flash("Email has already been taken", "info")
            return render_template('register.html')

    else:
        if "user" in session:
            return redirect(url_for("homepage"))
        return render_template('register.html')


@app.route('/home', methods=['GET', 'POST'])
def homepage():
    if "user" in session:
        user = session["user"]
        user_id = session["user_id"]

        topBookedHotels = retrieveUserMostBookedHotels(mongo, user_id)
        legend = 'Your Top Booked Hotels'
        labels = []
        values = []
        print(topBookedHotels)
        for item in topBookedHotels:
            labels.append(item['hotel_name'])
            values.append(item['hcount'])

        recentDurationOfStay = retrieveRecentDurationOfStay(mongo, user_id)
        labels1 = []
        values1 = []
        for item in recentDurationOfStay:
            labels1.append(item['hotel_name'])
            values1.append(item['datedifference'])

        recentAmtSpent = retrieveRecentAmtSpent(mongo, user_id)
        labels2 = []
        values2 = []
        for item in recentAmtSpent:
            labels2.append(item['hotel_name'])
            values2.append(item['price'])

        latestTenReviews = getLatestTenReviews(mongo)
        history = getListOfReservationHistory(mongo, user_id)
        bookings = getListOfUpcomingBooking(mongo, user_id)

        for i in bookings:
            i['start_date'] = i['start_date'].replace(',', '')
            i['end_date'] = i['end_date'].replace(',', '')
            startDate = datetime.datetime.strptime(
                i['start_date'], '%Y-%m-%d %H:%M:%S')
            endDate = datetime.datetime.strptime(
                i['end_date'], '%Y-%m-%d %H:%M:%S')
            nights = abs((endDate - startDate).days)
            i['startDate'] = startDate.strftime("%x")
            i['endDate'] = endDate.strftime("%x")
            i['startTime'] = startDate.strftime("%I:%M %p")
            i['endTime'] = endDate.strftime("%I:%M %p")
            i['nights'] = nights
            i['totalPrice'] = (nights * math.trunc(i['price']))

        for t in history:
            t['start_date'] = t['start_date'].replace(',', '')
            t['end_date'] = t['end_date'].replace(',', '')
            startDate = datetime.datetime.strptime(
                t['start_date'], '%Y-%m-%d %H:%M:%S')
            endDate = datetime.datetime.strptime(
                t['end_date'], '%Y-%m-%d %H:%M:%S')
            t['start_date'] = startDate.strftime("%x")
            t['end_date'] = endDate.strftime("%x")
            t['price'] = (math.trunc(t['price']))

        return render_template('home.html', usr=user, bookings=bookings, bookingHistory=history, latestTenReviews=latestTenReviews, values=values, labels=labels, values1=values1, labels1=labels1, values2=values2, labels2=labels2)

        # return render_template('home.html', usr=user, values=values, labels=labels, legend=legend, bookings=bookings, latestTenReviews=latestTenReviews)

    else:
        return redirect(url_for("login"))


@app.route('/profile', methods=['GET', 'POST'])
def profile():
    if "user" in session:
        user = session["user"]
        user_id = session["user_id"]

        profile = getUserProfile(mongo)
        history = getListOfReservationHistory(mongo, ObjectId(user_id))

        if request.method == "POST":
            firstName = request.form["fname"]
            lastName = request.form["lname"]
            dateOfBirth = request.form["DOB"]
            userContact = request.form["contact"]
            address = request.form["address"]
            postal = request.form["postal"]

            profileData = (firstName, lastName, dateOfBirth,
                           address, postal, userContact)
            if (updateProfile(mongo, profileData)):
                flash("Profile updated", "info")
                return redirect(url_for("profile"))
            else:
                flash("Error in update details", "info")
                return render_template('profile.html')
        return render_template('profile.html', usr=user, profile=profile, history=history)

        # return render_template('profile.html', usr=user, bookings=bookings, profile=profile, history=history)
    else:
        return redirect(url_for("login"))


@app.route('/logout')
def logout():
    session['loggedin'] = False
    session.pop("user", None)
    flash("Logged Out Successfully!", "info")
    return redirect(url_for("login"))


@app.route('/reviews', methods=['GET', 'POST'])
def reviews():
    if "user" in session:

        if request.method == "POST":
            comment = request.form['comment']
            rating = request.form["rating"]
            hotel_id = request.form["hidden-hotel-id"]
            date_reviewed = datetime.datetime.now().strftime('%Y-%m-%d, %H:%M:%S')
            reviewDate = (comment, rating, hotel_id,
                          date_reviewed)

            createReview(mongo, reviewDate)
            flash("Review created Successfully!", "info")
            return redirect(url_for("profile"))


@app.route('/listings', methods=['GET', 'POST'])
def listings():
    user = None
    if "user" in session:
        user = session["user"]

    amenities = getListOfAmenities(mongo)
    ratings = getListOfRatings(mongo)
    crowdData = getListOfBusyPeriod(mongo)
    if request.method == "POST":
        if request.form['type'] == 'filter':
            logging.warning(request.form)
            pax = request.form["pax"]
            area = request.form["area"]
            start_date = request.form["startDate"]
            end_date = request.form["endDate"]
            amenities_filter = request.form.getlist("amenities")

            if not amenities_filter:
                for amenity in amenities:
                    amenities_filter.append(amenity['amenity_name'])

            print(amenities_filter)
            filter = {'pax': pax, 'area': area, 'amenities': amenities_filter,
                      'start_date': start_date, 'end_date': end_date}
            hotelData = retrieveHotelsFilter(
                mongo=mongo, area=area, start_date=start_date,
                end_date=end_date, amenities=amenities_filter)

            hotelsList = getListOfHotels(mongo)

            reviewsData = []

            for ho in hotelsList:
                reviewsData.append(getListOfReviews(mongo, ObjectId(ho)))

            if hotelData:
                return render_template('listings.html', usr=user, hotelData=hotelData, ratings=ratings,
                                       filter=filter, crowdData=crowdData, reviewsData=reviewsData,
                                       amenities=amenities)
            else:
                return render_template('listings.html', usr=user, ratings=ratings, filter=filter, amenities=amenities, crowdData=crowdData)

        elif request.form['type'] == 'booking':
            hotelid = request.form["hidden-hotel-id"]
            singleRooms = request.form.get(hotelid + "-room-type-single")
            doubleRooms = request.form.get(hotelid + "-room-type-double")
            tripleRooms = request.form.get(hotelid + "-room-type-tripple")
            quadRooms = request.form.get(hotelid + "-room-type-quad")

            print(singleRooms, doubleRooms, tripleRooms, quadRooms, hotelid)
            filter = ast.literal_eval(request.args.get('filter'))

            session['cart'].append({'hotel_id': hotelid, 'start_date': filter['start_date'],
                                    'end_date': filter['end_date'], 'pax': filter['pax'], 'single': singleRooms,
                                    'double': doubleRooms, 'triple': tripleRooms, 'quad': quadRooms})
            session.modified = True

            hotelData = retrieveHotelsFilter(
                mongo, area=filter['area'], start_date=filter['start_date'],
                end_date=filter['end_date'], amenities=filter['amenities'])

            if hotelData:
                return render_template('listings.html', usr=user, hotelData=hotelData,
                                       ratings=ratings, filter=filter, amenities=amenities, crowdData=crowdData)
            else:
                return render_template('listings.html', usr=user, ratings=ratings, filter=filter, amenities=amenities, crowdData=crowdData)

    return redirect(url_for('index'))


@app.route('/hotel', methods=['GET', 'POST'])
def hotel():
    if "user" in session:
        user = session["user"]
        return render_template('hotel.html', usr=user)
    else:
        return render_template('hotel.html')


@app.route('/cart', methods=['GET', 'POST'])
def cart():
    user = None
    if "user" in session:
        user = session["user"]

    if "cart" in session:
        cartData = session["cart"]
        room_types = ['single', 'double', 'triple', 'quad']
        x = 0
        cartItems = []
        for item in cartData:
            hotelid = cartData[x]['hotel_id']
            hotelids = mongo.db.hotels.find_one(
                {"_id": ObjectId(hotelid)})  # this retrieves 1 hotel row
            hotelname = hotelids['hotel_name']
            hotelimage = hotelids['hotel_image']
            for type in room_types:
                if item[type] and int(item[type]) > 0:
                    type2 = 'tripple' if type == 'triple' else type
                    roomandprice = mongo.db.hotels.aggregate([
                        {"$match": {"rooms.type": type2,
                                    "_id": ObjectId(hotelid)
                                    }},
                        {"$unwind": "$rooms"},
                        {"$match": {"rooms.type": type2}},
                        {"$group": {
                            "_id": "$_id",
                            "type": {"$push": "$rooms.type"},
                            "price": {"$push": "$rooms.price"},
                            "room_ids": {"$push": "$rooms._id"}
                        }}
                    ])
                    for i in roomandprice:
                        i['_id'] = str(i['_id'])
                        i['type'] = list(i['type'])
                        i['price'] = float(i['price'][0]) * int(item[type])
                        i['room_ids'] = str(i['room_ids'][0])
                        cartItems.append({'hotel_name': hotelname, 'hotel_img': hotelimage, 'start_date': item['start_date'],
                                          'end_ddate': item['end_date'], 'pax': item['pax'],
                                          # list(roomandprice[0]['type'][0]),
                                          'room_type': i['type'][0],
                                          'quantity': item[type],
                                          'price': float(i['price']),
                                          'room_idds': i['room_ids'],
                                          'hotelid': hotelid
                                          })
                    x = x + 1
        return render_template('cart.html', usr=user, cartItems=cartItems)
    else:
        return render_template('cart.html', usr=user)


@app.route('/checkout', methods=['GET', 'POST'])
def checkout():
    if "user" and "cart" in session:
        if "cart" != "":
            cartData = session["cart"]
            user = session["user"]
            return render_template('checkout.html', usr=user, cartData=cartData)
        else:
            flash("Cart is empty, unable to check out")
            redirect(url_for('cart'))
    else:
        return redirect(url_for('login'))


@app.route('/processcheckout', methods=['GET', 'POST'])
def processcheckout():
    if "user" and "cart" in session:
        if request.method == 'POST':
            i = 0
            for items in cartItems:
                startdate = cartItems[i]['start_date'] + ' 10:00:00'
                endddate = cartItems[i]['end_ddate'] + ' 12:00:00'
                resdate = datetime.datetime.today().strftime('%Y-%m-%d %H:%M:%S')
                price = cartItems[i]['price']
                pax = cartItems[i]['pax']
                hotelidd = cartItems[i]['hotelid']
                roomidd = cartItems[i]['room_idds']

                addtoReservations(mongo, startdate, endddate,
                                  resdate, pax, price, hotelidd, roomidd)

                i = i + 1
            ###########################
            flash('Payment Successful')

            return redirect(url_for('profile'))
    return render_template('checkout.html',  checkout=checkout)


if __name__ == "__main__":
    app.run(debug=True)

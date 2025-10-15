from flask import Flask, render_template, url_for, request, redirect, session, flash, jsonify
from datetime import datetime, timedelta
from flask_mysqldb import MySQL
from flask_bcrypt import Bcrypt
import MySQLdb.cursors
from src_mySQL.login import *
from src_mySQL.hotel import *
from src_mySQL.bookingManagement import *
from src_mySQL.processpayment import addtoRes, addtoBookings
import ast
import sys
import logging

app = Flask(__name__, static_url_path='/static/')

app.secret_key = "ad!!asd02938192HH#!0984n"
app.permanent_session_lifetime = timedelta(minutes=5)

app.config['MYSQL_HOST'] = 'rm-gs595dd89hu8175hl6o.mysql.singapore.rds.aliyuncs.com'
app.config['MYSQL_USER'] = 'ict1902632tyr'
app.config['MYSQL_PASSWORD'] = 'RYT2362091'
app.config['MYSQL_DB'] = 'sql1902632tyr'

mysql = MySQL(app)
bcrypt = Bcrypt(app)
cursor = MySQLdb.cursors.DictCursor
cartItems = []


@app.route('/', methods=['GET', 'POST'])
def index():
	if not session.get('cart'):
	    session['cart'] = []

	topratedhotels = retrieveTop5HighestRatingHotels(mysql, cursor)
	if "user" in session:
	    user = session["user"]
	    return render_template('index.html', usr=user, hotelData=topratedhotels)
	else:
	    return render_template('index.html', hotelData=topratedhotels)


@app.route('/login', methods=['GET', 'POST'])
def login():
    if request.method == "POST" and 'Email' in request.form and 'password' in request.form:
        session.permanent = True
        user = request.form["Email"]
        password = request.form["password"]
        if (validateUser(mysql, bcrypt, cursor, user, password)):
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

        if (registerUser(mysql, cursor, userData, profileData)):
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

        topBookedHotels = retrieveUserMostBookedHotels(mysql, cursor, user_id)
        legend = 'Your Top Booked Hotels'
        labels = []
        values = []
        for item in topBookedHotels:
            labels.append(item['hotel_name'])
            values.append(item['hcount'])

        recentDurationOfStay = retrieveRecentDurationOfStay(
            mysql, cursor, user_id)
        labels1 = []
        values1 = []
        for item in recentDurationOfStay:
            labels1.append(item['hotel_name'])
            values1.append(item['datedifference'])

        recentAmtSpent = retrieveRecentAmtSpent(mysql, cursor, user_id)
        labels2 = []
        values2 = []
        for item in recentAmtSpent:
            labels2.append(item['hotel_name'])
            values2.append(item['price'])

        bookings = getListOfUpcomingBooking(mysql, cursor, str(user_id))
        bookingHistory = retrieveBookingHistory(mysql, cursor, str(user_id))
        latestTenReviews = getLatestTenReviews(mysql, cursor)
        return render_template('home.html', usr=user,  values=values, labels=labels, values1=values1, labels1=labels1, values2=values2, labels2=labels2, bookings=bookings, bookingHistory=bookingHistory, latestTenReviews=latestTenReviews)

    else:
        return redirect(url_for("login"))


@app.route('/profile', methods=['GET', 'POST'])
def profile():
    if "user" in session:
        user = session["user"]
        user_id = session["user_id"]
        bookings = getListOfUpcomingBooking(mysql, cursor, str(user_id))
        profile = getUserProfile(mysql, cursor)
        history = getListOfReservationHistory(mysql, cursor, str(user_id))

        if request.method == "POST":
            firstName = request.form["fname"]
            lastName = request.form["lname"]
            dateOfBirth = request.form["DOB"]
            userContact = request.form["contact"]
            address = request.form["address"]
            postal = request.form["postal"]

            profileData = (firstName, lastName, dateOfBirth,
                           address, postal, userContact)
            if (updateProfile(mysql, cursor, profileData)):
                flash("Profile updated", "info")
                return redirect(url_for("profile"))
            else:
                flash("Error in update details", "info")
                return render_template('profile.html')

        return render_template('profile.html', usr=user, bookings=bookings, profile=profile, history=history)
    else:
        return redirect(url_for("login"))


@app.route('/logout')
def logout():
    session['loggedin'] = False
    session.pop("user", None)
    session.pop("cart", None)
    flash("Logged Out Successfully!", "info")
    return redirect(url_for("login"))


@app.route('/reviews', methods=['GET', 'POST'])
def reviews():
    if "user" in session:
        profile_id = session["profile_id"]
        if request.method == "POST":
            comment = request.form['comment']
            rating = request.form["rating"]
            hotel_id = request.form["hidden-hotel-id"]
            reviewDate = (comment, rating, hotel_id,
                          profile_id)
            createReview(mysql, cursor, reviewDate)
            flash("Review created Successfully!", "info")
            return redirect(url_for("profile"))


@app.route('/listings', methods=['GET', 'POST'])
def listings():
    user = None
    if "user" in session:
        user = session["user"]

    ratings = getListOfRatings(mysql, cursor)
    amenities = getListOfAmenities(mysql, cursor)

    if request.method == "POST":
        if request.form['type'] == 'filter':
            logging.warning(request.form)
            pax = request.form["pax"]
            area = request.form["area"]
            start_date = request.form["startDate"]
            end_date = request.form["endDate"]
            amenities_filter = request.form.getlist("amenities")

            # if not amenities_filter:
            #     for amenity in amenities:
            #         amenities_filter.append(amenity['amenity_name'])

            filter = {'pax': pax, 'area': area, 'amenities': amenities_filter,
                      'start_date': start_date, 'end_date': end_date}
            hotelData = retrieveHotelsFilter(
                mysql, cursor, area=area, start_date=start_date,
                end_date=end_date, amenities=amenities_filter)
            crowdData1 = []
            crowdData = []
            reviewsData = []

            for i in range(0, 31):
                busy_period = getListOfBusyPeriod(mysql, cursor, i)
                reviews = getListOfReviews(mysql, cursor, i)
                crowdData1.append(busy_period)
                reviewsData.append(reviews)
            for i in crowdData1:
                for t in i:
                    tempDict = {}
                    tempDict['ho_id'] = t['ho_id']
                    tempDict['month'] = t['month']
                    tempDict['crowd'] = t['crowd']
                    crowdData.append(tempDict)

            if hotelData:

                return render_template('listings.html', usr=user, hotelData=hotelData, ratings=ratings,
                                       filter=filter, crowdData=crowdData, reviewsData=reviewsData,
                                       amenities=amenities)
            else:
                return render_template('listings.html', usr=user, ratings=ratings, filter=filter, amenities=amenities)

        elif request.form['type'] == 'booking':
            hotelid = request.form["hidden-hotel-id"]
            singleRooms = request.form.get(hotelid + "-room-type-single")
            doubleRooms = request.form.get(hotelid + "-room-type-double")
            tripleRooms = request.form.get(hotelid + "-room-type-tripple")
            quadRooms = request.form.get(hotelid + "-room-type-quad")

            filter = ast.literal_eval(request.args.get('filter'))

            session['cart'].append({'hotel_id': hotelid, 'start_date': filter['start_date'],
                                    'end_date': filter['end_date'], 'pax': filter['pax'], 'single': singleRooms,
                                    'double': doubleRooms, 'triple': tripleRooms, 'quad': quadRooms})
            session.modified = True

            hotelData = retrieveHotelsFilter(
                mysql, cursor, area=filter['area'], start_date=filter['start_date'],
                end_date=filter['end_date'], amenities=filter['amenities'])

            if hotelData:
                return render_template('listings.html', usr=user, hotelData=hotelData,
                                       ratings=ratings, filter=filter, amenities=amenities)
            else:
                return render_template('listings.html', usr=user, ratings=ratings, filter=filter, amenities=amenities)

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
        cartItems = []
        for item in cartData:
            cursor1 = mysql.connection.cursor(cursor)
            cursor1.execute(f""" SELECT  hotel_name, hotel_image 
                                FROM    hotel 
                                WHERE   hotel_id = {item['hotel_id']} """)
            hotel_info = cursor1.fetchone()

            for type in room_types:
                if item[type] and int(item[type]) > 0:
                    type2 = 'tripple' if type == 'triple' else type
                    cursor1.execute(f""" SELECT price 
                                                    FROM 	room
                                                    WHERE 	hotel_id = {item['hotel_id']}
                                                            AND type = '{type2}' """)
                    result = cursor1.fetchone()
                    price = float(result['price']) * int(item[type])
                    price = "{:.2f}".format(price)

                    cartItems.append({'hotel_name': hotel_info['hotel_name'], 'hotel_img': hotel_info['hotel_image'],
                                      'start_date': item['start_date'], 'end_date': item['end_date'], 'pax': item['pax'],
                                      'room_type': type, 'quantity': item[type], 'price': f"{price}"})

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
        cartData = session["cart"]
        if request.method == 'POST':
            i = 0
            for items in cartItems:
                startdate = cartData[i]['start_date'] + ' 10:00:00'
                enddate = cartData[i]['end_date'] + ' 12:00:00'
                pax = cartData[i]['pax']
                price = cartItems[i]['price']
                custid = session['user_id']
                hotelid = cartData[i]['hotel_id']
                roomtype = cartItems[i]['room_type']
                resdate = datetime.today().strftime('%Y-%m-%d %H:%M:%S')
                # INSERT SQL STATEMENTS HERE
                addtoRes(mysql, cursor, startdate, enddate,
                         resdate, pax, price, custid, hotelid)
                addtoBookings(mysql, cursor, roomtype, hotelid)
                i = i + 1
            ###########################
            flash('Payment Successful')

            return redirect(url_for('profile'))
    return render_template('checkout.html', cartData=cartData, checkout=checkout)


if __name__ == "__main__":
    app.run(debug=True)
